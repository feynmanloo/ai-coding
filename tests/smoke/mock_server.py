"""Minimal Qoder API stub for CLI smoke tests (run with: python3 -I mock_server.py <port> <log-file>).

Records every request (method, path, query, headers subset, body) as JSON lines in <log-file> so the smoke
script can assert what the CLI actually sent. Responses are canned per route; unknown routes return 200 {}.
"""
import json
import sys
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

PORT = int(sys.argv[1])
LOG = sys.argv[2]
ORG = "/v1/organizations/org_test"


def error(status, code, message):
    return status, {"requestId": "req_mock_1", "code": code, "message": message, "details": ["mock"]}


MEMBER = {
    "id": "m_1", "userId": "u_1", "name": "张三", "email": "zhangsan@example.com",
    "role": "org_member", "status": "ENABLED",
    "futureField": {"nested": [1, 2, 3]},  # unknown field: exercises AdditionalProperties under AOT
}


def route(method, path, query, body):
    if path == "/v1/public/meta" and method == "GET":
        return 200, {"egressIps": [{"ip": "1.2.3.4", "ipVersion": "ipv4"}], "domains": [{"pattern": "*.qoder.com", "details": [{"domain": "api.qoder.com", "purpose": "api"}]}]}
    if path == f"{ORG}/members" and method == "GET":
        if query.get("nextToken") == ["t2"]:
            return 200, {"members": [dict(MEMBER, id="m_2", userId="u_2")], "maxResults": 1}
        return 200, {"members": [MEMBER], "maxResults": 1, "nextToken": "t2"}
    if path == f"{ORG}/members" and method == "POST":
        return 201, {"id": "m_new", "userId": "u_new", "email": (body or {}).get("email")}
    if path == f"{ORG}/members/m_badshape" and method == "GET":
        return 200, {"id": 12345, "name": ["not", "a", "string"]}
    if path == f"{ORG}/members/m_1" and method == "GET":
        return 200, MEMBER
    if path == f"{ORG}/members/m_1" and method == "DELETE":
        return 200, {"id": "m_1", "hasBillingCycleUsage": False}
    if path == f"{ORG}/members/emailInvitations" and method == "GET":
        return 200, {}
    if path == f"{ORG}/groups" and method == "POST":
        return 201, {"id": "g_1", "organizationId": "org_test", "displayName": (body or {}).get("displayName"),
                     "source": "manual", "isManaged": False, "memberCount": len((body or {}).get("userIds") or [])}
    if path == f"{ORG}/billing-groups/resolve" and method == "POST":
        ids = (body or {}).get("userIds") or []
        return 200, {"succeeded": len(ids) - 1, "failed": [{"userId": ids[-1], "reason": "not_unassigned"}]}
    if path.startswith(f"{ORG}/members/") and method in ("GET", "DELETE"):
        return error(404, "NotFound", "member not found")
    if path.endswith("/export"):
        return 200, "commit_id,author\nabc123,张三\n"
    return 200, {}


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

        if self.headers.get("Authorization") == "Bearer bad-key":
            status, payload = error(401, "Unauthorized", "invalid api key")
        else:
            status, payload = route(self.command, url.path, query, body)

        if isinstance(payload, str):
            data, ctype = payload.encode("utf-8"), "text/csv; charset=utf-8"
        else:
            data, ctype = json.dumps(payload, ensure_ascii=False).encode("utf-8"), "application/json"
        self.send_response(status)
        self.send_header("Content-Type", ctype)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    do_GET = do_POST = do_PUT = do_PATCH = do_DELETE = handle_any


ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
