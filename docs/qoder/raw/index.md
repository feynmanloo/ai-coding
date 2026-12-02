# OpenAPI 概览

> 面向外部集成方：Qoder OpenAPI 的适用对象、阅读顺序、能力与前置条件。

本文档说明如何通过 **Qoder OpenAPI** 在组织维度管理成员、群组、计费组和模型可见范围，并查询用量与 AI 代码相关数据。组织管理与用量查询使用目标组织的 **API Key**；签发服务账号短期 Token 使用该服务账号自己的长期 Key。

[域名及出口 IP](/zh/account/teams/openapi/service-egress-ips)无需认证，不需要 API Key 或组织 ID，可直接查询 Qoder 在当前环境的访问域名和公网出口 IP，用于配置防火墙或 IP／域名白名单。

## 适用对象

- 组织 **管理员** 或受委托的 **集成 / 运维 / 数据** 人员，需在系统外自动化拉取 Teams 数据时阅读本文。
- 调用方应具备基本的 **HTTPS**、**JSON** 与 **REST** 使用经验。

## 建议阅读顺序

按官网侧边栏顺序阅读即可与集成步骤一致：

1. **[约定与规范](/zh/account/teams/openapi/conventions)** — 接入点、认证、分页、错误格式与字段命名。
2. **[获取 API Key](/zh/account/teams/openapi/get-api-key)** — 在控制台创建密钥。
3. **[API Key 安全](/zh/account/teams/openapi/api-key-security)** — 保管、轮换与泄露处置。
4. **[出口 IP API](/zh/account/teams/openapi/service-egress-ips)** — 无需认证查询 Qoder 访问域名和公网出口 IP，用于配置防火墙白名单。
5. **[成员 API](/zh/account/teams/openapi/members)** — 成员邀请、列表、详情、统计、配额与相关管理接口。
6. **[群组 API](/zh/account/teams/openapi/groups)** — 群组及群组成员关系。
7. **[计费组 API](/zh/account/teams/openapi/billing-groups)** — Credits 归属、计费组上限、成员与统计期间用量。
8. **[模型 API](/zh/account/teams/openapi/models)** — 模型档位、新模型及其按群组的可见范围。
9. [用量 API](/zh/account/teams/openapi/usage) — 用量事件与汇总、服务账号用量事件与汇总，以及资源包和席位月查询。
10. **[AI 代码指标与追踪](/zh/account/teams/openapi/ai-code-metrics)** — 聚合统计、提交归因及明细 / 导出。
11. [服务账号 API](/zh/account/teams/openapi/service-accounts) — 管理账号、Credits 上限、长期 Key 和短期 Token。
12. [企业专属市场 API](/zh/account/teams/openapi/enterprise-market) — 集合、Plugin、Skill、Connector、分类及下发策略。

## 组织级接口的能力与范围（摘要）

| 类别   | 说明                                                         |
| ---- | ---------------------------------------------------------- |
| 鉴权   | 请求头 `Authorization: Bearer <api_key>`，Key 与组织绑定。           |
| 数据范围 | 仅可访问该 Key 对应组织下的数据；具体字段以各接口说明为准。                           |
| 基础路径 | 组织相关接口以 `/v1/organizations/{organization_id}` 为前缀（详见约定文档）。 |

<Warning>
  API Key 与创建人具备**同类资源访问与操作能力**（在产品与权限模型允许范围内）。请勿将密钥提交到仓库、聊天或邮件中明文传播。
</Warning>

## 组织 ID

调用组织级接口前，请从 Qoder Web 控制台组织设置或组织 URL 中获取 **`organization_id`**（下文示例中用 `org_xxx` 表示占位符，请替换为实际值）。

## 获取帮助

若接口返回错误，请记录响应体中的 **`requestId`** 并向 Qoder 支持提供该 ID，便于排查。
