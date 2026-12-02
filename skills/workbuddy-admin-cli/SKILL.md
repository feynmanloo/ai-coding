---
name: workbuddy-admin-cli
description: 管理腾讯云代码助手（WorkBuddy）企业：企业成员与用户（含批量添加）、企业信息与 License 概览、成员授权与撤销、额度与用量明细、模型（内置/自定义/统一）可见性与启停、用户组及成员管理、技能与专家（含分类、包上传）、对话日志（已废弃）、可观测（Trace/会话/指标）、连接器与下发策略、企业资源额度。当用户要查询或修改 WorkBuddy（腾讯云代码助手）企业的成员、License、额度、用量、模型、用户组、技能、专家、连接器或可观测数据时使用 workbuddy-admin-cli 命令行工具。
---

# workbuddy-admin-cli

`workbuddy-admin-cli` 封装了腾讯云代码助手（WorkBuddy）企业管理 OpenAPI（107 个接口）。它**默认只读**，stdout 只输出解包信封后的 JSON 结果，stderr 输出结构化错误，退出码有固定含义。

## 准备

1. 确认已安装：`workbuddy-admin-cli --version`。未安装时按仓库 README 安装（`install.sh workbuddy` / `install.ps1 -Product workbuddy`）。
2. 需要以下环境变量（由用户自行设置，**不要索要、打印或写入文件**）：
   - `WORKBUDDY_API_KEY`：企业应用 API Key（`pt_` 前缀，管理后台「开放平台」创建企业应用后生成），**只能**通过环境变量提供。个人 API Key 无效（401）；
   - `WORKBUDDY_ENTERPRISE_ID`：企业 ID（也可以在命令后加 `--enterprise-id`）。所有接口按企业硬隔离，必须提供；
   - `WORKBUDDY_BASE_URL`：可选。默认 `https://api.copilot.tencent.com/api/v1`（标准版）。VPC 专享版为 `https://{enterpriseId}.copilot.qq.com/api/v1`，私有化部署为企业自定义域名——这两种情况必须设置。
   缺少这些变量时命令会报错（退出码 2 或 4），此时告诉用户缺哪个变量，不要去猜。

## 发现命令

命令格式为 `workbuddy-admin-cli <资源> [子资源] <动作> [选项]`，**全局选项写在命令之后**。

- `workbuddy-admin-cli --help`：列出全部命令及一句话说明。
- `workbuddy-admin-cli <命令> --help`：查看选项、必填项和约束。**第一次使用某个命令前先看它的 `--help`**，不要凭印象猜选项名。
- `workbuddy-admin-cli cli-schema`：以 JSON 输出全部命令与选项，适合程序化检索。

| 资源 | 用途 |
|---|---|
| `members`、`users` | `members` 是新 `/openapi` 接口（分页列表、批量添加）；`users` 是旧接口（列表、更新信息、删除、改密码）。优先用 `members` |
| `enterprise` | 企业基础信息、License 信息、指标数据下载地址（v1/v2） |
| `metrics`、`dashboard` | 旧看板指标；仪表盘分析（活跃/对话/补全/代码生成、成员数据分页） |
| `license` | License 概览、成员授权状态查询、批量授权/撤销 |
| `usage` | 额度控制周期、企业默认额度、成员额度与用量、限额配置、用量明细（V2 游标） |
| `models` | 统一模型列表/详情/启停/可见范围；`models builtin` / `models custom` 分来源管理；`models available` 查用户可用模型 |
| `groups` | 用户组及组成员（增删、全量覆盖） |
| `skills`、`experts` | 技能/专家列表、详情、上传（multipart）、更新、删除、启停、可见范围；`categories` 管理分类 |
| `session-logs` | 对话日志（**已废弃**，新应用请用 `observability`） |
| `observability` | Trace 查询/详情/导出、对话统计、会话查询、指标汇总/时序/聚合记录 |
| `resources` | 企业资源额度概览 |
| `connectors`、`connector-policies` | 连接器（自建创建/更新/启停/可见范围/凭证/MCP/Gateway 配置）；下发策略及成员权限查询 |

## 安全规则（必须遵守）

1. **只读优先**。只要不带 `--allow-write`，CLI 就会拦截所有写操作（退出码 5，不会发出请求）。
2. **执行任何写操作之前，必须先向用户说明将执行的完整命令和影响，并得到用户的明确确认**，然后才能加 `--allow-write` 执行。一次确认只对应这一条命令，不要沿用到其他写操作。
3. 写操作的判定以 CLI 为准：`--help` 的说明里标了「写操作」，或者执行时返回退出码 5。大量查询接口用 POST 实现（`license members query`、`usage members query`、所有 `observability` 与 `dashboard` 查询），它们是只读的，无需 `--allow-write`。
4. 不可逆或高影响的操作要额外提醒用户：`users delete`、`models custom delete`、`skills delete`、`experts delete`、`connectors delete`、`connector-policies delete`、`groups members replace`（全量覆盖，未列出的成员会被移除）。
5. **不要自动重试写操作**。遇到超时或网络错误时，先用对应的读命令确认当前状态，再决定是否重试，并征得用户同意。
6. **敏感输出**：`connectors set-credential` 轮换凭证后返回的密钥只出现一次，不要在回复中复述或写入日志，提示用户立即妥善保存。密码类操作（`users set-password`）的请求体通过 `--body @file` 或 `--body -` 传入，不要放在命令行参数明文里。

## 输入

- 简单参数直接用选项传入。数组选项用逗号分隔。不要重复写同一个选项，只有最后一个会生效。
- 复杂请求体（批量添加成员、授权/撤销名单、额度调整、可见范围设置等）用 `--body '<json>'`、`--body @file.json` 或 `--body -`（从标准输入读取）传入；提供 `--body` 时会忽略其他请求选项。请求体结构见命令的 `--help`。
- **可观测接口的时间参数是 Unix 秒**（不是 RFC 3339）。数据范围限制：仅近 30 天、**单次跨度 ≤ 7 天**、每页 ≤ 50 条。更长的区间要分段查询并合并结果；端点包含两端时，相邻分段不要重叠。
- 用量明细（`usage members detail`）V2 游标模式限制 90 天窗口；V1 兼容模式 31 天。
- 批量接口有大小上限（如 `members add` 单批成员数），以各命令 `--help` 与错误信息为准。

## 输出与分页

- stdout 是解包信封后的 JSON 结果（`data` 字段），可以直接解析。WorkBuddy 的响应包在 `{code, msg, requestId, data}` 信封里，CLI 已解包并在 `code != 0` 时报业务错误（退出码 6）。
- 列表命令默认只返回一页。需要全部数据时加 `--all`，CLI 会按该接口的分页方式（页码或游标）自动翻页并合并结果。数据量可能很大时，配合 `--max-items N`。
- 分页参数不统一：`members list` 用 `--page-num/--page-size`，`users list` 用 `--page/--page-size`，可观测接口分页在请求体里。手动翻页时以 `--help` 为准。
- 回答用户时做汇总和归纳（数量、Top N、异常项），不要把大段原始 JSON 直接贴给用户。

## 退出码与错误处理

失败时 stderr 输出 `{"error":{"exitCode":..,"httpStatus":..,"code":..,"message":..,"requestId":..,"command":..}}`。

| 退出码 | 含义 | 处理方式 |
|---|---|---|
| 0 | 成功 | — |
| 1 | 内部错误 | 报告给用户，附上 stderr |
| 2 | 用法或参数错误 | 查看 `--help` 修正参数后重试 |
| 3 | 网络错误 | 读命令可以稍后重试；写命令先查询确认状态 |
| 4 | 认证或授权失败 | API Key 无效/过期、个人 Key 误用、权限不足。请用户检查环境变量，不要反复重试 |
| 5 | 写操作被拦截 | 按「安全规则」征得用户确认后，加 `--allow-write` 重新执行 |
| 6 | API 业务错误 | HTTP 可能仍是 200 但 `code != 0`。按 `code` 判断原因（如 `EDITION_NOT_SUPPORTED` 表示该版本不支持此接口），向用户说明，并附上 `requestId` |
| 7 | 批量操作部分成功 | stdout 中仍有结果。找出失败项告诉用户，只针对失败项考虑重试 |

## 常见任务示例

```bash
# 企业概览与 License
workbuddy-admin-cli enterprise info
workbuddy-admin-cli license overview

# 成员管理（新接口）
workbuddy-admin-cli members list --keyword zhang
workbuddy-admin-cli members list --all --page-size 200

# 授权状态查询（POST 但只读）
workbuddy-admin-cli license members query --body @members.json

# 用量
workbuddy-admin-cli usage quota-cycle
workbuddy-admin-cli usage default-quota get
workbuddy-admin-cli usage members detail --body '{"startTime":1790000000,"endTime":1790086400}'

# 可观测（Unix 秒时间、单次跨度 ≤ 7 天、每页 ≤ 50）
workbuddy-admin-cli observability traces query --body '{"startTime":1790000000,"endTime":1790086400,"pageSize":50}'

# 在用户确认后批量授权
workbuddy-admin-cli license members grant --body @grant.json --allow-write
```

其他命令执行前请先用 `--help` 核对选项。
