"""Minimal WorkBuddy (Tencent Code Assistant) API stub for CLI smoke tests.

Run with: python3 -I workbuddy_mock_server.py <port> <log-file>

Envelope: {"code":0, "msg":"OK", "requestId":"req_mock", "data": <payload>}.
Business errors use HTTP 200 + code != 0. Auth failures use HTTP 401.
"""
import json
import sys
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

PORT = int(sys.argv[1])
LOG = sys.argv[2]
EID = "eid_test"
BASE = f"/api/v1/enterprises/{EID}"


def envelope(data=None, code=0, msg="OK", request_id="req_mock_1"):
    return {"code": code, "msg": msg, "requestId": request_id, "data": data}


MEMBER = {
    "userId": "u_1", "name": "张三", "email": "zhangsan@example.com",
    "departmentId": "dept_0", "departmentName": "研发部", "joinTime": 1700000000,
    "futureField": {"nested": [1, 2, 3]},  # unknown field: exercises AdditionalProperties under AOT
}


def route(method, path, query, body):
    # Health-check probe (used by smoke script to wait for readiness).
    if path == f"{BASE}/openapi/resources/overview" and method == "GET":
        return 200, envelope({"licensedSeats": 100, "usedSeats": 42})

    # Multipart skill upload.
    if path == f"{BASE}/openapi/skills" and method == "POST":
        return 200, envelope({"skillRef": "sk_new", "name": "uploaded-skill"})

    # Members list (page-based).
    if path == f"{BASE}/openapi/members" and method == "GET":
        page = int(query.get("pageNum", ["1"])[0])
        if page >= 2:
            return 200, envelope({"items": [dict(MEMBER, userId="u_2")], "totalCount": 2, "pageNum": page, "pageSize": 20})
        return 200, envelope({"items": [MEMBER], "totalCount": 2, "pageNum": 1, "pageSize": 20})

    if path == f"{BASE}/openapi/members/add" and method == "POST":
        return 200, envelope({"successList": [{"userId": "u_new"}], "failedList": []})

    # Legacy users list.
    if path == f"{BASE}/users" and method == "GET":
        return 200, envelope({"users": [MEMBER], "total": 1})

    # Spec drift: 200 body that does not match the envelope (no code field).
    if path == f"{BASE}/openapi/groups/badshape" and method == "GET":
        return 200, {"unexpected": "shape", "note": "no code field"}

    # Business error (code != 0, HTTP 200).
    if path == f"{BASE}/openapi/license/members/grant" and method == "POST":
        return 200, envelope(None, code=10001, msg="EDITION_NOT_SUPPORTED: this operation requires flagship edition")

    # Write success.
    if path.endswith("/delete") and method == "POST":
        return 200, envelope({})
    if path.endswith("/toggle") and method == "POST":
        return 200, envelope({})
    if path.endswith("/update") and method == "POST":
        return 200, envelope({})

    # Default: empty success envelope.
    return 200, envelope({})


class Handler(BaseHTTPRequestHandler):
    def log_message(self, *args):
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

        auth = self.headers.get("Authorization") or ""
        if auth == "Bearer bad-key":
            # OAuth-style token error shape.
            data = json.dumps({"error": "invalid_token", "error_description": "token expired"}).encode("utf-8")
            self.send_response(401)
            self.send_header("Content-Type", "application/json")
            self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            self.wfile.write(data)
            return

        status, payload = route(self.command, url.path, query, body)
        data = json.dumps(payload, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    do_GET = do_POST = do_PUT = do_DELETE = handle_any


ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
