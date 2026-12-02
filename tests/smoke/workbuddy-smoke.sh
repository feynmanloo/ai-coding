#!/usr/bin/env bash
# Smoke tests for workbuddy-admin-cli against a local mock API. Intended for the Native AOT binary.
# Usage: tests/smoke/workbuddy-smoke.sh <path-to-workbuddy-admin-cli>
set -uo pipefail

BIN="${1:?usage: workbuddy-smoke.sh <path-to-workbuddy-admin-cli>}"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
PORT="${SMOKE_PORT:-18775}"
LOG="$WORK/requests.jsonl"
touch "$LOG"

python3 -I "$HERE/workbuddy_mock_server.py" "$PORT" "$LOG" &
MOCK_PID=$!
trap 'kill $MOCK_PID 2>/dev/null; wait $MOCK_PID 2>/dev/null; rm -rf "$WORK"' EXIT
for _ in $(seq 50); do curl -s "http://127.0.0.1:$PORT/api/v1/enterprises/eid_test/openapi/resources/overview" >/dev/null && break; sleep 0.1; done
: >"$LOG"

# The /api/v1 prefix lives in the server URL (not the paths), so the mock base URL must carry it.
export WORKBUDDY_BASE_URL="http://127.0.0.1:$PORT/api/v1"
export WORKBUDDY_ENTERPRISE_ID="eid_test"
export WORKBUDDY_API_KEY="test-key"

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

BASE="/api/v1/enterprises/eid_test"

# --- help / version (no network) ---
run 0 "help" -- --help;                  check "help lists members" "'members list' in out"
run 0 "version" -- --version;            check "version" "out.strip() != ''"
run 0 "members help" -- members list --help; check "members list help shows --all" "'--all' in out and '--allow-write' in out"

# --- reads ---
run 0 "resources overview" -- resources overview
check "overview json" "j(out)['licensedSeats'] == 100 and reqs[0]['authorization'] == 'Bearer test-key'"

run 0 "members list" -- members list
check "members list page" "j(out)['items'][0]['userId'] == 'u_1' and reqs[0]['path'] == '/api/v1/enterprises/eid_test/openapi/members'"
check "unknown fields survive AOT serialization" "j(out)['items'][0]['futureField'] == {'nested': [1, 2, 3]}"
check "non-ascii output is not escaped" "'张三' in out"

run 0 "members list --all" -- members list --all --page-size 1
check "pagination merged" "[m['userId'] for m in j(out)['items']] == ['u_1', 'u_2'] and len(reqs) == 2"

run 0 "users list (legacy envelope)" -- users list
check "legacy envelope unwrapped" "j(out)['users'][0]['userId'] == 'u_1'"

# A 2xx body that violates the envelope must be reported clearly, not silently parsed as null.
run 6 "spec drift -> api error" -- groups get --group-id badshape
check "spec drift message" "'响应与规范不一致' in j(err)['error']['message']"

# --- read-only gate ---
run 5 "delete blocked without --allow-write" -- users delete --user-id u_1
check "blocked: no request, structured error" "reqs == [] and j(err)['error']['exitCode'] == 5 and '--allow-write' in j(err)['error']['message'] and j(err)['error']['command'] == 'users delete'"

run 0 "delete allowed with --allow-write" -- users delete --user-id u_1 --allow-write
check "delete sent" "reqs[0]['method'] == 'POST' and reqs[0]['path'].endswith('/users/u_1/delete')"

# --- errors: HTTP 200 + code != 0 is a business error ---
run 6 "code != 0 -> business error" -- license members grant --body '{}' --allow-write
check "business error structured" "j(err)['error']['exitCode'] == 6 and j(err)['error']['code'] == '10001' and j(err)['error']['requestId'] == 'req_mock_1' and 'EDITION_NOT_SUPPORTED' in j(err)['error']['message']"

WORKBUDDY_API_KEY=bad-key run 4 "401 oauth-style -> auth error" -- members list
check "401 structured" "j(err)['error']['httpStatus'] == 401 and j(err)['error']['code'] == 'invalid_token' and 'token expired' in j(err)['error']['message']"

env -u WORKBUDDY_API_KEY "$BIN" members list >"$OUT" 2>"$ERR" </dev/null; code=$?
if [[ $code == 2 ]] && grep -q WORKBUDDY_API_KEY "$ERR"; then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); echo "FAIL [missing key]: exit $code"; cat "$ERR"; fi

run 2 "bad option value -> usage" -- members list --page-size notanumber
check "usage error structured" "j(err)['error']['exitCode'] == 2"

# --- request body via --body @file ---
echo '{"nickname":"新人"}' >"$WORK/body.json"
run 0 "users update --body @file" -- users update --user-id u_1 --body "@$WORK/body.json" --allow-write
check "update body sent" "reqs[0]['method'] == 'POST' and reqs[0]['path'].endswith('/users/u_1/update') and reqs[0]['body'] == {'nickname': '新人'}"

# --- help and schema for write commands (must not be blocked by the read-only gate) ---
run 0 "write command help without --allow-write" -- users delete --help
check "write help shown" "'--user-id' in out and reqs == []"

# "--help" consumed as an option value: CAF does not show help, so the command body runs; it must not reach the API.
run 5 "help bypass attempt stays blocked" -- users delete --enterprise-id --help --user-id u_1
check "bypass: no request" "reqs == [] and j(err)['error']['exitCode'] == 5"

run 0 "cli-schema" -- cli-schema
check "schema lists all commands" "len(j(out)) == 108 and any(c['CommandName'] == 'observability traces query' for c in j(out))"

# --- multipart upload (skills) ---
printf 'PK\003\004fake-zip-content' >"$WORK/skill.zip"
run 0 "multipart upload" -- skills upload --package "$WORK/skill.zip" --body '{"name":"my-skill","displayName":"My Skill"}' --allow-write
check "multipart parts" "reqs[0]['contentType'].startswith('multipart/form-data') and 'name=\"package\"' in reqs[0]['rawBody'] and 'filename=\"skill.zip\"' in reqs[0]['rawBody'] and 'name=\"name\"' in reqs[0]['rawBody'] and 'my-skill' in reqs[0]['rawBody']"

# --- path parameters are escaped (no path traversal into other endpoints) ---
run 0 "reserved chars in id are escaped" -- groups get --group-id "a/b?c"
check "escaped path" "reqs[0]['path'] == '$BASE/openapi/groups/a%2Fb%3Fc' and reqs[0]['query'] == {}"
run 2 "dot-dot id rejected" -- groups get --group-id ..
check "dot-dot: no request" "reqs == []"

echo
echo "smoke: $PASS passed, $FAIL failed"
[[ $FAIL == 0 ]]
