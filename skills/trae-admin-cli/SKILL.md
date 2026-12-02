---
name: trae-admin-cli
description: 管理 TRAE 企业（旗舰版）：成员的增删改与邀请、密码重置、部门管理、成员用量限额（quota）、AI 用量与贡献率统计、MCP 使用排行、模型用量、用量明细、管理员与 OpenAPI 审计日志。当用户要查询或修改 TRAE 企业的成员、部门、用量限额、统计报表或审计日志时使用 trae-admin-cli 命令行工具。
---

# trae-admin-cli

`trae-admin-cli` 封装了 TRAE 企业开放平台 OpenAPI（`/openapi/v1`，共 32 个命令）。它**默认只读**，stdout 只输出 JSON 结果（已剥离 `{code, message, request_id, data}` 信封，只输出 `data`），stderr 输出结构化错误，退出码有固定含义。

## 准备

1. 确认已安装：`trae-admin-cli --version`。未安装时按仓库 README 安装（`install.sh trae` / `install.ps1 -Product trae`）。
2. 仅**旗舰版**企业可用；标准版调用会报权限错误（`code` 30017）。
3. 需要以下环境变量（由用户自行设置，**不要索要、打印或写入文件**）：
   - `TRAE_APP_ID` / `TRAE_APP_SECRET`：应用凭据（TRAE 企业版控制台「企业配置 > 开放平台 > 应用凭据」创建），**只能**通过环境变量提供；
   - `TRAE_BASE_URL`：可选，默认 `https://console.enterprise.trae.cn`（已配置专属域名的企业改用自己的域名）。
   缺少凭据时报错（退出码 2），此时告诉用户缺哪个变量，不要去猜。CLI 自动完成两步鉴权（取 access_token、过期自动刷新），无需手动管理 token。

## 发现命令

命令格式为 `trae-admin-cli <资源> [子资源] <动作> [选项]`，**全局选项写在命令之后**。

- `trae-admin-cli --help`：列出全部命令及一句话说明。
- `trae-admin-cli <命令> --help`：查看选项、必填项和约束（如时间跨度上限）。**第一次使用某个命令前先看它的 `--help`**，不要凭印象猜选项名。
- `trae-admin-cli cli-schema`：以 JSON 输出全部命令与选项，适合程序化检索。

| 资源 | 用途 |
|---|---|
| `users` | 成员列表/批量详情、添加/邀请/更新/移除、密码重置（批量接口支持部分成功）；`users quota get/set` 查询与设置成员用量限额 |
| `departments` | 部门创建/更新/删除（批量）、详情、批量查询、子部门列表、关键字搜索 |
| `stats` | 活跃成员数；`stats ai`（企业/部门/成员 AI 用量指标）；`stats contribution`（commit/仓库 AI 贡献率）；`stats mcp`（MCP 使用排行）；`stats models`（成员/部门模型用量）；`stats usage`（成员/会话用量明细） |
| `audit` | 管理员操作日志（`admin-logs`）与 OpenAPI 调用日志（`openapi-logs`） |

## 关键语义

- **时间参数**：统计接口用 `--start-date/--end-date`（YYYY-MM-DD，跨度 ≤ 180 天）；模型用量与用量明细/审计日志用 `--start-time/--end-time`（Unix 秒，跨度 ≤ 180 天）。分页统一 `--page/--page-size` + `--all`/`--max-items` 自动翻页。
- **批量部分成功**：`users add/invite/update/delete/reset-passwords`、`users quota set`、`departments batch-create/delete` 顶层 `code=0` 不代表全部成功，需检查输出中的 `failed_items`/`failed_users`；存在失败项时退出码为 **7**，结果仍输出到 stdout。
- **复杂请求体**用 `--body <json|@file|->` 传入完整 JSON（如批量添加成员、按模型设置超额限额），提供时忽略其他选项；`users add/reset-passwords` 的密码优先 `--password-stdin` 从 stdin 读取。
- **列表选项**（`--user-ids`、`--department-ids`、`--session-ids` 等）只接受逗号分隔。
- 凭据按 scope 授权（如 `users:read`、`quota:write`）；权限不足报 `code` 30017。

## 输出与错误

- stdout：仅结果 JSON（成功时为解包后的 `data`，snake_case 字段与 API 一致）。
- stderr：`{"error":{"exitCode":..,"httpStatus":..,"code":..,"message":..,"requestId":..}}`。

| 退出码 | 含义 |
|---|---|
| 0 | 成功 |
| 1 | 未预期的内部错误 |
| 2 | 用法或参数错误、缺少环境变量 |
| 3 | 网络错误 |
| 4 | 认证授权失败（凭据错误 `code` 1001、token 失效 1002、权限不足 30017、HTTP 401/403） |
| 5 | 写操作被只读门控拦截 |
| 6 | API 业务错误（如 `code` 4001 参数无效、30100 部门不存在；HTTP 200 也可能携带业务错误） |
| 7 | 批量操作部分成功（检查 `failed_items` / `failed_users`） |

限流：读 ≤ 5 QPS、写 ≤ 3 QPS；超限 HTTP 429 + `code` 64290，读命令会自动重试。完整错误码表见 `docs/trae/raw/error-codes.md`。

## 只读门控与写操作

默认只放行读命令；写命令必须显式加全局选项 `--allow-write`（只能命令行传入，无环境变量开关）。**执行任何写操作前先向用户确认**（说明将修改的数据与影响范围），用户同意后再加 `--allow-write` 执行。
