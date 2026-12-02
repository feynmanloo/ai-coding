---
name: qoder-admin-cli
description: 管理 Qoder 团队/企业组织：成员与席位、邮件邀请与加入申请、群组、计费组与额度上限、Credits 用量与资源包、模型可见性策略、服务账号与 Key、AI 代码统计、企业专属市场（Plugin/Skill/Connector）。当用户要查询或修改 Qoder 组织的成员、席位、用量、额度、群组、模型策略、服务账号或企业市场内容时使用 qoder-admin-cli 命令行工具。
---

# qoder-admin-cli

`qoder-admin-cli` 封装了 Qoder 组织管理 OpenAPI（101 个接口）。它**默认只读**，stdout 只输出 JSON 结果，stderr 输出结构化错误，退出码有固定含义。

## 准备

1. 确认已安装：`qoder-admin-cli --version`。未安装时按仓库 README 安装（`install.sh qoder` / `install.ps1 -Product qoder`）。
2. 需要以下环境变量（由用户自行设置，**不要索要、打印或写入文件**）：
   - `QODER_API_KEY`：组织 API Key，**只能**通过环境变量提供；
   - `QODER_ORG_ID`：组织 ID（也可以在命令后加 `--org-id`）；
   - `QODER_BASE_URL`：可选，默认 `https://api.qoder.com`。
   缺少这些变量时命令会报错（退出码 2 或 4），此时告诉用户缺哪个变量，不要去猜。

## 发现命令

命令格式为 `qoder-admin-cli <资源> [子资源] <动作> [选项]`，**全局选项写在命令之后**。

- `qoder-admin-cli --help`：列出全部命令及一句话说明。
- `qoder-admin-cli <命令> --help`：查看选项、必填项和约束（如时间跨度上限）。**第一次使用某个命令前先看它的 `--help`**，不要凭印象猜选项名。
- `qoder-admin-cli cli-schema`：以 JSON 输出全部命令与选项，适合程序化检索。

| 资源 | 用途 |
|---|---|
| `members` | 成员列表/详情/统计、角色、改名、重置密码、移除；`members quota` 查询成员用量配额；`members addon-cap` 设置 Add-On 上限 |
| `invitations` | 管理员发出的**邮件邀请**（send / resend / cancel / delete） |
| `join-requests` | 用户提交的**加入申请**（approve / reject），注意与 invitations 不同 |
| `invite-link`、`invite-codes` | 邀请链接开关与邀请码 |
| `groups` | 群组及群组成员（只有 `source=manual` 的群组可写，SCIM 群组只读；`--user-ids` 填**用户 ID**，不是成员 ID） |
| `billing-groups` | 计费组、成员分配、Credits 上限（`set-limit`）、用量与统计期间 |
| `usage` | 组织/成员用量事件与汇总、共享资源包、席位·月批次与消耗 |
| `models` | 模型档位与可见性策略、新模型默认可见性 |
| `service-accounts` | 服务账号、长期 Key、短期 Token、服务账号用量 |
| `ai-code` | AI 代码统计：概览、趋势、成员排名、仓库、Commit/Change 明细与 CSV 导出 |
| `market` | 企业专属市场：分类、集合、内容（Plugin/Skill/Connector）、发布与下发策略、公共市场导入 |
| `meta get` | 查询 Qoder 域名与出口 IP（防火墙白名单用，无需 Key） |

## 安全规则（必须遵守）

1. **只读优先**。只要不带 `--allow-write`，CLI 就会拦截所有写操作（退出码 5，不会发出请求）。
2. **执行任何写操作之前，必须先向用户说明将执行的完整命令和影响，并得到用户的明确确认**，然后才能加 `--allow-write` 执行。一次确认只对应这一条命令，不要沿用到其他写操作。
3. 写操作的判定以 CLI 为准：`--help` 的说明里标了「写操作」，或者执行时返回退出码 5。有些 POST 接口其实只是查询（例如 `members quota batch-get`、`ai-code commits detail`），无需 `--allow-write`；反过来，`billing-groups resolve` 看似是查询，实际会移动成员归属，属于写操作。
4. 不可逆或高影响的操作要额外提醒用户：`members delete`、`service-accounts archive`（不可撤销）、`service-accounts keys revoke/rotate`、`billing-groups set-limit 0`（冻结）、`models update-policy`、`market extensions delete`。
5. **不要自动重试写操作**。遇到超时、5xx、409 时，先用对应的读命令确认当前状态，再决定是否重试，并征得用户同意。这一点对 `join-requests approve`、`members reset-password`、`market extensions publish`、`market marketplace import` 尤其重要。
6. **敏感输出**：`service-accounts keys create/rotate` 和 `service-accounts token create` 返回的明文 token 只会出现这一次。`market extensions download-url` 返回的是短期地址。不要在回复中复述这些值，也不要写入日志或文件，只提示用户立即妥善保存。密码只能通过 `--password-stdin` / `--new-password-stdin` 从标准输入传入，不要放在命令行参数里。

## 输入

- 简单参数直接用选项传入。数组选项用逗号分隔：`--member-ids m_1,m_2`。不要重复写同一个选项，只有最后一个会生效。
- 复杂请求体用 `--body '<json>'`、`--body @file.json` 或 `--body -`（从标准输入读取）传入；提供 `--body` 时会忽略其他请求选项。请求体结构见命令的 `--help`（会提示对应的 schema 名和示例）。
- 时间参数一般用 RFC 3339（如 `2026-11-01T00:00:00Z`），以各命令 `--help` 为准。很多用量接口限制**单次跨度不超过 7 天**，`ai-code` 的统计接口限制不超过 90 天。超过时要分段查询并合并结果；端点包含两端时，相邻分段不要重叠。
- 账期参数（`service-accounts list --period-start/--period-end`）必须**原样**使用 `service-accounts usage periods` 返回的值，不要截断，也不要自己计算。

## 输出与分页

- stdout 是解包后的 JSON 结果，可以直接解析。`ai-code commits export` / `ai-code changes export` 输出的是 CSV 原文。
- 列表命令默认只返回一页。需要全部数据时加 `--all`，CLI 会按该接口的分页方式（游标或页码）自动翻页并合并结果。数据量可能很大时，配合 `--max-items N`：达到 N 条后在当前页结束处停止，结果里会保留可续查的 `nextToken`（页码分页的接口则提示下一页页码）。
- 不同接口的分页参数不一样（`--max-results/--next-token`、`--page/--page-size`、`--page-size/--page-token`），手动翻页时以 `--help` 为准。
- 回答用户时做汇总和归纳（数量、Top N、异常项），不要把大段原始 JSON 直接贴给用户。

## 退出码与错误处理

失败时 stderr 输出 `{"error":{"exitCode":..,"httpStatus":..,"code":..,"message":..,"requestId":..,"command":..}}`。

| 退出码 | 含义 | 处理方式 |
|---|---|---|
| 0 | 成功 | — |
| 1 | 内部错误 | 报告给用户，附上 stderr |
| 2 | 用法或参数错误 | 查看 `--help` 修正参数后重试 |
| 3 | 网络错误 | 读命令可以稍后重试；写命令先查询确认状态 |
| 4 | 认证或授权失败 | API Key 无效、过期、权限不足或组织 ID 不匹配。请用户检查环境变量，不要反复重试 |
| 5 | 写操作被拦截 | 按「安全规则」征得用户确认后，加 `--allow-write` 重新执行 |
| 6 | API 业务错误 | 按 `code` 判断原因（如 `NotFound`、`OrganizationPlanCapabilityForbidden` 表示组织套餐不支持该功能），向用户说明，并附上 `requestId` |
| 7 | 批量操作部分成功 | stdout 中仍有结果。找出失败项（如 `failedEmails`、`failed`）告诉用户，只针对失败项考虑重试 |

## 常见任务示例

```bash
# 成员与席位
qoder-admin-cli members stats
qoder-admin-cli members list --email someone@example.com
qoder-admin-cli members quota get --member-id m_xxx

# 某段时间的组织用量（跨度 ≤ 7 天，更长的区间要分段查询）
qoder-admin-cli usage events --start-date 2026-11-01T00:00:00Z --end-date 2026-11-07T23:59:59Z --all --max-items 5000

# 计费组：先列出计费组，再在用户确认后设置上限
qoder-admin-cli billing-groups list --all
qoder-admin-cli billing-groups set-limit --billing-group-id bg_xxx --limit-amount 500 --allow-write

# 批量邀请（可能部分成功：退出码 7，失败项在 failedEmails 中）
qoder-admin-cli invitations send --emails a@example.com,b@example.com --allow-write
```

其他命令执行前请先用 `--help` 核对选项。
