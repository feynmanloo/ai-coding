#!/usr/bin/env bash
# Smoke tests for qoder-admin-cli against a local mock API. Intended for the Native AOT binary.
# Usage: tests/smoke/qoder-smoke.sh <path-to-qoder-admin-cli>
set -uo pipefail

BIN="${1:?usage: qoder-smoke.sh <path-to-qoder-admin-cli>}"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
PORT="${SMOKE_PORT:-18765}"
LOG="$WORK/requests.jsonl"
touch "$LOG"

python3 -I "$HERE/mock_server.py" "$PORT" "$LOG" &
MOCK_PID=$!
trap 'kill $MOCK_PID 2>/dev/null; wait $MOCK_PID 2>/dev/null; rm -rf "$WORK"' EXIT
for _ in $(seq 50); do curl -s "http://127.0.0.1:$PORT/v1/public/meta" >/dev/null && break; sleep 0.1; done
: >"$LOG"

export QODER_BASE_URL="http://127.0.0.1:$PORT"
export QODER_ORG_ID="org_test"
export QODER_API_KEY="test-key"

PASS=0; FAIL=0
OUT="$WORK/out"; ERR="$WORK/err"

# run <expected-exit> <description> -- <args...>
run() {
  local expected="$1" desc="$2"; shift 3
  : >"$LOG"
  "$BIN" "$@" >"$OUT" 2>"$ERR" </dev/null
  local code=$?
  if [[ "$code" == "$expected" ]]; then
    LAST_OK=1
  else
    LAST_OK=0
    echo "FAIL [$desc]: exit $code, expected $expected"; sed 's/^/  stdout: /' "$OUT" | head -5; sed 's/^/  stderr: /' "$ERR" | head -5
  fi
}
# check <description> <python-expression over out/err/reqs>
check() {
  local desc="$1" expr="$2"
  if [[ "$LAST_OK" == 1 ]] && python3 -I - "$OUT" "$ERR" "$LOG" "$expr" <<'PY'
import json, sys
out_text = open(sys.argv[1], encoding="utf-8").read()
err_text = open(sys.argv[2], encoding="utf-8").read()
reqs = [json.loads(l) for l in open(sys.argv[3], encoding="utf-8") if l.strip()]
def j(text):
    return json.loads(text)
ok = eval(sys.argv[4], {"out": out_text, "err": err_text, "reqs": reqs, "j": j})
sys.exit(0 if ok else 1)
PY
  then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); [[ "$LAST_OK" == 1 ]] && { echo "FAIL [$desc]: check failed: $expr"; sed 's/^/  stdout: /' "$OUT" | head -5; sed 's/^/  stderr: /' "$ERR" | head -5; }; fi
}

# --- help / version (no network) ---
run 0 "help" -- --help;                  check "help lists members" "'members list' in out"
run 0 "version" -- --version;            check "version" "out.strip() != ''"
run 0 "members help" -- members list --help; check "members list help shows --all" "'--all' in out and '--allow-write' in out"

# --- reads ---
run 0 "meta get (no key needed)" -- meta get
check "meta get json" "j(out)['egressIps'][0]['ip'] == '1.2.3.4' and reqs[0]['authorization'] is None"

# A 2xx body that violates the spec must be reported clearly, not as a raw body dump.
run 6 "spec drift -> api error" -- members get --member-id m_badshape
check "spec drift message" "'响应与规范不一致' in j(err)['error']['message']"

run 0 "members list" -- members list --max-results 1
check "members list page" "j(out)['nextToken'] == 't2' and reqs[0]['query']['maxResults'] == ['1'] and reqs[0]['authorization'] == 'Bearer test-key'"
check "unknown fields survive AOT serialization" "j(out)['members'][0]['futureField'] == {'nested': [1, 2, 3]}"
check "non-ascii output is not escaped" "'张三' in out"

run 0 "members list --all" -- members list --all
check "pagination merged" "[m['id'] for m in j(out)['members']] == ['m_1', 'm_2'] and 'nextToken' not in j(out) and len(reqs) == 2"

run 0 "members get" -- members get --member-id m_1
check "member json" "j(out)['id'] == 'm_1'"

# --- read-only gate ---
run 5 "delete blocked without --allow-write" -- members delete --member-id m_1
check "blocked: no request, structured error" "reqs == [] and j(err)['error']['exitCode'] == 5 and '--allow-write' in j(err)['error']['message'] and j(err)['error']['command'] == 'members delete'"

run 0 "delete allowed with --allow-write" -- members delete --member-id m_1 --allow-write
check "delete sent" "reqs[0]['method'] == 'DELETE' and reqs[0]['path'].endswith('/members/m_1')"

# --- errors ---
run 6 "404 -> api error" -- members get --member-id m_missing
check "404 structured" "j(err)['error']['httpStatus'] == 404 and j(err)['error']['code'] == 'NotFound' and j(err)['error']['requestId'] == 'req_mock_1'"

QODER_API_KEY=bad-key run 4 "401 -> auth error" -- members list
check "401 structured" "j(err)['error']['httpStatus'] == 401 and j(err)['error']['code'] == 'Unauthorized'"

env -u QODER_API_KEY "$BIN" members list >"$OUT" 2>"$ERR" </dev/null; code=$?
if [[ $code == 2 ]] && grep -q QODER_API_KEY "$ERR"; then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); echo "FAIL [missing key]: exit $code"; cat "$ERR"; fi

run 2 "bad option value -> usage" -- members list --max-results notanumber
check "usage error structured" "j(err)['error']['exitCode'] == 2 and 'max-results' in j(err)['error']['message']"

# --- request body via --body @file ---
echo '{"email":"new@example.com","name":"新人","password":"P@ssw0rd!","role":"org_member"}' >"$WORK/body.json"
run 0 "members create --body @file" -- members create --body "@$WORK/body.json" --allow-write
check "create body sent" "reqs[0]['method'] == 'POST' and reqs[0]['body']['email'] == 'new@example.com' and reqs[0]['body']['role'] == 'org_member'"

# --- help and schema for write commands (must not be blocked by the read-only gate) ---
run 0 "write command help without --allow-write" -- members delete --help
check "write help shown" "'--member-id' in out and reqs == []"

# "--help" consumed as an option value: CAF does not show help, so the command body runs; it must not reach the API.
run 5 "help bypass attempt stays blocked" -- members delete --org-id --help --member-id m_1
check "bypass: no request" "reqs == [] and j(err)['error']['exitCode'] == 5"

run 0 "cli-schema" -- cli-schema
if [[ "${QODER_DOUBAO_FULL_SMOKE:-0}" == 1 ]]; then
  check "full Doubao schema lists all commands and local auth" "len(j(out)) == 105 and {'market extensions publish','login','status','logout'} <= {c['CommandName'] for c in j(out)}"
  run 2 "invalid login arguments" -- login --force
  check "invalid login does not contact API" "reqs == [] and j(err)['error']['code'] == 'INVALID_ARGUMENTS'"
else
  check "schema lists all commands" "len(j(out)) == 102 and any(c['CommandName'] == 'market extensions publish' for c in j(out))"
fi

run 5 "resolve is a write" -- billing-groups resolve --user-ids u_1 --billing-group-id bg_1
check "resolve blocked" "reqs == []"

# --- path parameters are escaped (no path traversal into other endpoints) ---
run 6 "reserved chars in id are escaped" -- members get --member-id "a/b?c"
check "escaped path" "reqs[0]['path'] == '/v1/organizations/org_test/members/a%2Fb%3Fc' and reqs[0]['query'] == {}"
run 2 "dot-dot id rejected" -- members get --member-id ..
check "dot-dot: no request" "reqs == []"

# --- other request/response shapes ---
echo '{"displayName":"研发","userIds":["u_1","u_2"]}' >"$WORK/group.json"
run 0 "groups create --body @file" -- groups create --body "@$WORK/group.json" --allow-write
check "group body sent" "reqs[0]['body'] == {'displayName': '研发', 'userIds': ['u_1', 'u_2']} and j(out)['memberCount'] == 2"

run 0 "groups members remove sends DELETE body" -- groups members remove --group-id g_1 --user-ids u_1,u_2 --allow-write
check "delete body" "reqs[0]['method'] == 'DELETE' and reqs[0]['body'] == {'userIds': ['u_1', 'u_2']}"

run 7 "partial success -> 7" -- billing-groups resolve --user-ids u_1,u_2 --billing-group-id bg_1 --allow-write
check "partial result on stdout" "j(out)['failed'][0]['userId'] == 'u_2'"

run 0 "csv export is raw" -- ai-code commits export --start-date 2026-11-01T00:00:00Z --end-date 2026-11-02T00:00:00Z
check "csv bytes" "out == 'commit_id,author\\nabc123,张三\\n'"

printf 'PK\003\004fake-zip-content' >"$WORK/ext.zip"
run 0 "multipart publish" -- market extensions publish --collection-id col_1 --file "$WORK/ext.zip" --metadata '{"type":"Skill"}' --allow-write
check "multipart parts" "reqs[0]['contentType'].startswith('multipart/form-data') and 'name=\"file\"' in reqs[0]['rawBody'] and 'name=\"metadata\"' in reqs[0]['rawBody'] and 'application/zip' in reqs[0]['rawBody'] and 'application/json' in reqs[0]['rawBody']"

echo
echo "smoke: $PASS passed, $FAIL failed"
[[ $FAIL == 0 ]]
