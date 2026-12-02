#!/usr/bin/env bash
# Smoke tests for trae-admin-cli against a local mock API. Intended for the Native AOT binary.
# Usage: tests/smoke/trae-smoke.sh <path-to-trae-admin-cli>
set -uo pipefail

BIN="${1:?usage: trae-smoke.sh <path-to-trae-admin-cli>}"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
PORT="${SMOKE_PORT:-18766}"
LOG="$WORK/requests.jsonl"
touch "$LOG"

python3 -I "$HERE/trae-mock.py" "$PORT" "$LOG" &
MOCK_PID=$!
trap 'kill $MOCK_PID 2>/dev/null; wait $MOCK_PID 2>/dev/null; rm -rf "$WORK"' EXIT
for _ in $(seq 50); do
  curl -s -o /dev/null -X POST "http://127.0.0.1:$PORT/openapi/v1/auth/token" \
    -H 'Content-Type: application/json' -d '{"app_id":"warmup","app_secret":"warmup"}' && break
  sleep 0.1
done
: >"$LOG"

export TRAE_BASE_URL="http://127.0.0.1:$PORT"
export TRAE_APP_ID="test-app"
export TRAE_APP_SECRET="test-secret"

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
def tok():
    return [r for r in reqs if r["path"] == "/openapi/v1/auth/token"]
def api():
    return [r for r in reqs if r["path"] != "/openapi/v1/auth/token"]
def body(req):
    return req.get("body") or {}
ok = eval(sys.argv[4], {"out": out_text, "err": err_text, "reqs": reqs, "j": j, "tok": tok, "api": api, "body": body})
sys.exit(0 if ok else 1)
PY
  then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); [[ "$LAST_OK" == 1 ]] && { echo "FAIL [$desc]: check failed: $expr"; sed 's/^/  stdout: /' "$OUT" | head -5; sed 's/^/  stderr: /' "$ERR" | head -5; }; fi
}

# --- help / version (no network) ---
run 0 "help" -- --help;                  check "help lists users list" "'users list' in out"
run 0 "version" -- --version;            check "version" "out.strip() != ''"
run 0 "users help" -- users list --help; check "users list help shows --all" "'--all' in out and '--allow-write' in out"

# --- two-step auth: token fetch, code 1002 refresh + replay ---
run 0 "users list (first call refreshes expired token)" -- users list --page-size 1
check "token fetched then refreshed" "len(tok()) == 2 and tok()[0]['body']['app_id'] == 'test-app'"
check "replayed with fresh token" "api()[0]['authorization'] == 'Bearer tok_1' and api()[1]['authorization'] == 'Bearer tok_2'"
check "users list json" "j(out)['items'][0]['user_id'] == 1001 and j(out)['pagination']['total'] == 2"
check "unknown fields survive AOT serialization" "j(out)['items'][0]['futureField'] == {'nested': [1, 2, 3]}"
check "non-ascii output is not escaped" "'张三' in out"

run 0 "users list --all" -- users list --page-size 1 --all
check "pagination merged" "[u['user_id'] for u in j(out)['items']] == [1001, 1002] and len(api()) == 2"

run 0 "users batch-get" -- users batch-get --user-ids u_1,u_2
check "batch-get body" "body(api()[0]).get('user_ids') == ['u_1', 'u_2'] and j(out)['items'][1]['user_id'] == 1002"

run 0 "departments get" -- departments get --department-id d_1
check "department json" "j(out)['department_id'] == 'd_1' and j(out)['futureField'] == ['unknown']"

run 0 "stats active-members" -- stats active-members --start-date 2026-08-01 --end-date 2026-08-02
check "active members json" "j(out)['total_active_users'] == 5"

# --- errors: HTTP 200 + code != 0 (business error), 1002 refresh exhaustion ---
run 6 "200 + code 30100 -> api error" -- departments get --department-id d_missing
check "30100 structured" "j(err)['error']['exitCode'] == 6 and j(err)['error']['code'] == '30100' and j(err)['error']['requestId'] == 'req_mock_1' and j(err)['error']['command'] == 'departments get'"

run 4 "persistent 1002 -> auth error after one refresh" -- departments get --department-id d_expired
check "1002 refreshed once then reported" "len(tok()) == 2 and len(api()) == 2 and j(err)['error']['exitCode'] == 4 and j(err)['error']['code'] == '1002'"

# --- 429 + Retry-After is retried by the read request options ---
run 0 "429 then success" -- stats active-members --start-date rl --end-date 2026-08-02
check "429 retried" "len([r for r in api() if r['path'].endswith('/active-users')]) == 2 and j(out)['total_active_users'] == 5"

# --- read-only gate ---
run 5 "delete blocked without --allow-write" -- users delete --user-ids u_1
check "blocked: no request, structured error" "reqs == [] and j(err)['error']['exitCode'] == 5 and '--allow-write' in j(err)['error']['message'] and j(err)['error']['command'] == 'users delete'"

run 0 "delete allowed with --allow-write" -- users delete --user-ids u_1 --allow-write
check "delete sent with JSON body" "api()[0]['method'] == 'DELETE' and body(api()[0]).get('user_ids') == ['u_1']"

# --- batch partial success -> exit 7, result still on stdout ---
run 0 "users add single member" -- users add --email a@example.com --user-name 张三 --role member --activate-member true --password 'P@ssw0rd!' --allow-write
check "add body sent" "body(api()[0])['users'][0]['email'] == 'a@example.com' and body(api()[0])['users'][0]['activate_member'] == True and body(api()[0])['users'][0]['role'] == 'member'"

echo '{"users":[{"email":"a@example.com","user_name":"甲","role":"member","activate_member":true},{"email":"b@example.com","user_name":"乙","role":"member","activate_member":true}]}' >"$WORK/add.json"
run 7 "users add --body @file partial" -- users add --body "@$WORK/add.json" --allow-write
check "partial result on stdout" "j(out)['failed_items'][0]['email'] == 'b@example.com'"

# --- secrets via stdin (never on the command line) ---
: >"$LOG"
printf 'P@ssw0rd!\n' | "$BIN" users reset-passwords --user-id u_1 --password-stdin --allow-write >"$OUT" 2>"$ERR"; code=$?
if [[ "$code" == 0 ]]; then LAST_OK=1; else LAST_OK=0; FAIL=$((FAIL + 1)); echo "FAIL [reset-passwords stdin]: exit $code"; sed 's/^/  stderr: /' "$ERR" | head -5; fi
check "password sent in body" "body(api()[0])['users'][0]['password'] == 'P@ssw0rd!'"

# --- usage errors ---
run 2 "bad option value -> usage" -- users list --page notanumber
check "usage error structured" "j(err)['error']['exitCode'] == 2 and 'page' in j(err)['error']['message']"

run 2 "bad enum value -> usage" -- stats contribution repos --start-date 2026-08-01 --end-date 2026-08-02 --sort-by bogus
check "bad enum structured" "j(err)['error']['exitCode'] == 2 and 'sort-by' in j(err)['error']['message']"

run 2 "tri-state bool value -> usage" -- users list --include-subtree maybe
check "bad bool structured" "j(err)['error']['exitCode'] == 2 and 'include-subtree' in j(err)['error']['message']"

env -u TRAE_APP_ID -u TRAE_APP_SECRET "$BIN" users list >"$OUT" 2>"$ERR" </dev/null; code=$?
if [[ $code == 2 ]] && grep -q TRAE_APP_ID "$ERR"; then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); echo "FAIL [missing credentials]: exit $code"; cat "$ERR"; fi

TRAE_APP_SECRET=wrong-secret "$BIN" users list >"$OUT" 2>"$ERR" </dev/null; code=$?
if [[ $code == 4 ]] && grep -q 1001 "$ERR"; then PASS=$((PASS + 1)); else FAIL=$((FAIL + 1)); echo "FAIL [bad credentials -> code 1001]: exit $code"; cat "$ERR"; fi

# --- write command help must not be blocked and must not reach the API ---
run 0 "write command help without --allow-write" -- users delete --help
check "write help shown" "'--user-ids' in out and reqs == []"

# --- quota ---
run 0 "users quota get" -- users quota get --emails zhangsan@example.com
check "quota get body" "body(api()[0]).get('emails') == ['zhangsan@example.com']"

run 5 "quota set blocked" -- users quota set --quota-type price --emails a@example.com
check "quota set: no request" "reqs == []"

run 0 "quota set allowed" -- users quota set --quota-type price --emails a@example.com --allow-write
check "quota set body" "body(api()[0]).get('trae_model_quota_type') == 'price' and body(api()[0]).get('emails') == ['a@example.com']"

# --- misc shapes ---
run 0 "departments search" -- departments search --keyword 研发
check "search query" "api()[0]['query']['keyword'] == ['研发']"

run 0 "departments children --all" -- departments list-children --department-id 0 --page-size 1 --all
check "children merged" "len(j(out)['items']) == 2 and len(api()) == 2"

run 0 "stats usage session" -- stats usage session --session-ids s_1
check "session body" "body(api()[0]).get('session_ids') == ['s_1'] and j(out)['items'][0]['session_id'] == 's_1'"

run 0 "audit admin-logs" -- audit admin-logs --start-time 1780000000 --end-time 1780600000
check "admin logs query" "api()[0]['query']['start_time'] == ['1780000000'] and j(out)['items'] == []"

# --- path parameters are escaped (no path traversal into other endpoints) ---
run 6 "reserved chars in id are escaped" -- departments get --department-id "a/b?c"
check "escaped path" "api()[0]['path'] == '/openapi/v1/departments/a%2Fb%3Fc' and api()[0]['query'] == {}"
run 2 "dot-dot id rejected" -- departments get --department-id ..
check "dot-dot: no request" "reqs == []"

run 0 "cli-schema" -- cli-schema
check "schema lists all commands" "len(j(out)) == 33 and any(c['CommandName'] == 'stats contribution commits' for c in j(out))"

echo
echo "smoke: $PASS passed, $FAIL failed"
[[ $FAIL == 0 ]]
