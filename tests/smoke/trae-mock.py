"""Minimal TRAE Enterprise OpenAPI stub for CLI smoke tests (run with: python3 -I trae-mock.py <port> <log-file>).

Records every request (method, path, query, headers subset, body) as JSON lines in <log-file> so the smoke
script can assert what the CLI actually sent. Responses are canned per route, always in the documented
envelope {code, message, request_id, data}; unknown routes return code 0 with empty data.

Auth simulation:
- POST /openapi/v1/auth/token issues sequential tokens tok_1, tok_2, ...; the very first token (tok_1) is
  already expired, so the first business call gets HTTP 200 + code 1002 and the CLI must refresh and replay.
- Wrong credentials get HTTP 200 + code 1001 (business error in a 200 envelope, per the docs).
- Department "d_expired" keeps returning code 1002 to exercise refresh-exhaustion -> exit 4.
"""

import json
import sys
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

PORT = int(sys.argv[1])
LOG = sys.argv[2]

APP_ID = "test-app"
APP_SECRET = "test-secret"

TOKEN_COUNTER = {"n": 0}
RATE_LIMIT_COUNTERS = {}


def ok(data):
    return 200, {"code": 0, "message": "success", "request_id": "req_mock_1", "data": data}, {}


def err(code, message, status=200, headers=None):
    return status, {"code": code, "message": message, "request_id": "req_mock_1"}, headers or {}


USER = {
    "user_id": 1001, "email": "zhangsan@example.com", "user_name": "张三",
    "role": "member", "status": "active",
    "futureField": {"nested": [1, 2, 3]},  # unknown field: exercises AdditionalProperties under AOT
}

DEPARTMENT = {
    "department_id": "d_1", "name": "研发部", "parent_department_id": "0",
    "futureField": ["unknown"],  # unknown field: exercises AdditionalProperties under AOT
}


def pagination(page, page_size, total):
    return {"page": page, "page_size": page_size, "total": total, "total_pages": (total + page_size - 1) // page_size}


def route(method, path, query, body, auth):
    if path == "/openapi/v1/auth/token" and method == "POST":
        if (body or {}).get("app_id") == APP_ID and (body or {}).get("app_secret") == APP_SECRET:
            TOKEN_COUNTER["n"] += 1
            return ok({"access_token": f"tok_{TOKEN_COUNTER['n']}", "expire": 7200, "token_type": "Bearer"})
        return err(1001, "鉴权失败，或 App Key 不存在")

    # --- business routes: bearer token required ---
    if not (auth or "").startswith("Bearer "):
        return err(1001, "missing bearer token", status=401)
    if auth == "Bearer tok_1":
        return err(1002, "访问令牌无效或已过期")

    if path == "/openapi/v1/users" and method == "GET":
        page = int(query.get("page", ["1"])[0])
        return ok({
            "items": [dict(USER, user_id=1000 + page, email=f"user{page}@example.com")],
            "pagination": pagination(page, 1, 2),
        })

    if path == "/openapi/v1/users/batch-get" and method == "POST":
        ids = (body or {}).get("user_ids") or []
        return ok({"items": [dict(USER, user_id=1001 + i) for i in range(len(ids))], "not_found_user_ids": [], "not_found_emails": []})

    if path == "/openapi/v1/users/add" and method == "POST":
        users = (body or {}).get("users") or []
        # Partial success by design: the second and later items fail, so the smoke test sees exit code 7.
        failed = [{"index": i, "email": u.get("email"), "code": 30001, "message": "user already exists"}
                  for i, u in enumerate(users) if i > 0]
        return ok({"success_count": len(users) - len(failed), "failed_items": failed})

    if path == "/openapi/v1/users" and method == "DELETE":
        ids = (body or {}).get("user_ids") or []
        return ok({"success_count": len(ids), "failed_items": []})

    if path == "/openapi/v1/users/reset_password" and method == "POST":
        return ok({"success_count": 1, "failed_items": []})

    if path == "/openapi/v1/departments" and method == "POST":
        return ok({"department_id": "d_new"})

    if path == "/openapi/v1/departments/search" and method == "GET":
        return ok({"items": [dict(DEPARTMENT)], "pagination": pagination(1, 100, 1)})

    if path.startswith("/openapi/v1/departments/") and "/children" not in path and method == "GET":
        department_id = path.rsplit("/", 1)[-1]
        if department_id == "d_expired":
            return err(1002, "访问令牌无效或已过期")
        if department_id != "d_1":
            return err(30100, "部门不存在")
        return ok(dict(DEPARTMENT))

    if path.endswith("/children") and method == "GET":
        page = int(query.get("page", ["1"])[0])
        return ok({
            "items": [dict(DEPARTMENT, department_id=f"d_p{page}")],
            "pagination": pagination(page, 1, 2),
        })

    if path == "/openapi/v1/departments/batch-get" and method == "POST":
        ids = (body or {}).get("department_ids") or []
        return ok({"items": [dict(DEPARTMENT, department_id=i) for i in ids], "not_found_department_ids": []})

    if path == "/openapi/v1/statistics/active-users" and method == "GET":
        if query.get("start_date") == ["rl"]:
            RATE_LIMIT_COUNTERS["active-users"] = RATE_LIMIT_COUNTERS.get("active-users", 0) + 1
            if RATE_LIMIT_COUNTERS["active-users"] == 1:
                return err(64290, "请求频率超限", status=429, headers={"Retry-After": "0"})
        return ok({"total_active_users": 5, "ide_active_users": 5})

    if path == "/openapi/v1/audit/admin-logs" and method == "GET":
        return ok({"items": [], "pagination": pagination(1, 50, 0)})

    if path == "/openapi/v1/quota/query_user_usage_quota" and method == "POST":
        return ok({
            "trae_model_quota_type": "price",
            "pooling_enabled": True,
            "quota_granularity": "per_model",
            "users": [{"user_id": "u_1", "email": "zhangsan@example.com", "basic_quota": 100}],
            "not_found_users": [],
        })

    if path == "/openapi/v1/quota/set_user_usage_quota" and method == "POST":
        return ok({"succeeded_users": (body or {}).get("user_ids") or [], "failed_users": [], "error_detail": None})

    if path == "/openapi/v1/statistics/session_usage_detail" and method == "POST":
        return ok({"items": [{"session_id": "s_1", "user_id": "u_1"}]})

    return ok({})


class Handler(BaseHTTPRequestHandler):
    def log_message(self, *args):  # keep test output clean
        pass

    def handle_any(self):
        url = urlparse(self.path)
        query = parse_qs(url.query)
        length = int(self.headers.get("Content-Length") or 0)
        raw = self.rfile.read(length) if length else b""
        content_type = self.headers.get("Content-Type") or ""
        body = None
        if raw and "json" in content_type:
            body = json.loads(raw)
        with open(LOG, "a", encoding="utf-8") as f:
            f.write(json.dumps({
                "method": self.command, "path": url.path, "query": query,
                "authorization": self.headers.get("Authorization"), "contentType": content_type,
                "body": body, "rawBody": None if body is not None else raw.decode("utf-8", "replace"),
            }, ensure_ascii=False) + "\n")

        status, payload, extra_headers = route(self.command, url.path, query, body, self.headers.get("Authorization"))

        data = json.dumps(payload, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        for key, value in extra_headers.items():
            self.send_header(key, value)
        self.end_headers()
        self.wfile.write(data)

    do_GET = do_POST = do_PUT = do_PATCH = do_DELETE = handle_any


ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
