# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目目标

开发三个面向 Agent 集成的企业席位管理 CLI：`trae-admin-cli`、`qoder-admin-cli`、`workbuddy-admin-cli`。每个 CLI 配套一个 SKILL，供 Agent 对 Trae / Qoder / WorkBuddy 企业席位、成员、License、用量等做精细化管理。

技术栈：
- .NET 10.0，Native AOT 发布（`PublishAot=true`）
- [AutoSDK](https://github.com/tryAGI/AutoSDK)：由 `docs/` 下的 OpenAPI 文档生成强类型 HTTP 客户端
- [ConsoleAppFramework](https://github.com/Cysharp/ConsoleAppFramework)（v5，基于 Source Generator，零反射）：CLI 命令路由与参数绑定

## 当前状态

`qoder-admin-cli` 已实现（101 个操作 + `cli-schema`），SKILL 在 `skills/qoder-admin-cli/SKILL.md`；`trae-admin-cli` 已实现（32 个命令 + `cli-schema`，两步鉴权与信封校验在 `TraeContext`/`TraeAuthHandler`/`TraeEnvelope`），SKILL 在 `skills/trae-admin-cli/SKILL.md`；`workbuddy-admin-cli` 已实现（107 个操作 + `cli-schema`，标注覆盖层 `docs/workbuddy/annotations.yaml` + `scripts/apply-workbuddy-annotations.mjs`），SKILL 在 `skills/workbuddy-admin-cli/SKILL.md`。解决方案 `ai-coding.slnx`：`src/AdminCli.Core`、`src/AdminCli.Cli.Shared`（共享源码，非项目）、`src/Qoder.Admin.Cli`、`src/Trae.Admin.Cli`、`src/WorkBuddy.Admin.Cli`、`tests/AdminCli.Core.Tests`、`tests/smoke`。CI/CD：`.github/workflows/ci.yml`（main/PR）与 `release.yml`（从 main 手动触发自动递增补丁号，或推送 `v0.1.x` 标签 → 8 个 RID 的 AOT 制品 + SKILL + `install.sh`/`install.ps1` + `SHA256SUMS` 发到 GitHub Release；新增 CLI 时把产品加入两个 workflow 的 `product` 矩阵）。

## 常用命令

```bash
cd scripts && npm install                     # 一次性：安装 yaml 依赖
./scripts/fetch-qoder-docs.sh                 # 重新抓取官网文档到 docs/qoder/raw/（git diff 查看变化）
./scripts/fetch-trae-docs.sh                  # 同上，docs/trae/raw/；docs.trae.cn 拒绝通用 UA，可用 TRAE_DOCS_UA 覆盖默认值
node scripts/merge-spec.mjs <qoder|trae>      # fragments → docs/<product>-admin-openapi.yaml（校验 operationId/schema 冲突、悬空 $ref）
node scripts/check-coverage.mjs <qoder|trae>  # raw markdown 中的接口 vs 规范中的接口，必须完全一致
npx @redocly/cli lint docs/<product>-admin-openapi.yaml   # 规范校验（规则见 redocly.yaml）
scripts/generate-sdk.sh qoder                 # merge → coverage → 命令清单 → AutoSDK 生成 Sdk/ → 路径参数转义后处理（autosdk 为本地工具，见 dotnet-tools.json）
node scripts/gen-cli-manifest.mjs qoder src/Qoder.Admin.Cli/Manifest/CommandManifest.g.cs   # 只改了 x-cli-* 时单独重生成清单

dotnet build src/Qoder.Admin.Cli -c Release  # 0 警告（警告即错误，含 trim/AOT 分析器）；Debug 构建启动时双向校验命令清单
dotnet test --project tests/AdminCli.Core.Tests                       # xunit v3 / Microsoft.Testing.Platform（global.json 已开启）
dotnet test --project tests/AdminCli.Core.Tests --filter-method "*CursorPager*"   # 单个测试
dotnet publish src/Qoder.Admin.Cli -c Release -r osx-arm64 -o artifacts/qoder-osx-arm64   # AOT
tests/smoke/qoder-smoke.sh artifacts/qoder-osx-arm64/qoder-admin-cli  # 对 AOT 二进制跑冒烟（自动启动 mock_server.py）
```

运行配置：`QODER_API_KEY`（仅环境变量）、`QODER_ORG_ID`/`--org-id`、`QODER_BASE_URL`/`--base-url`。全局选项写在命令之后：`qoder-admin-cli members delete --member-id x --allow-write`。

## 架构约定

完整原则与理由见 `docs/design-principles.md`（编码前必读）。要点：

- **AutoSDK 用 CLI 预生成**（非 Source Generator）：客户端生成到各 CLI 项目的 `Sdk/` 并提交，禁止手改（路径参数转义由生成脚本后处理）；预生成代码自带 AOT 安全的 `JsonSerializerContext`，因此**每产品一个项目**，无需 Models/CLI 双项目拆分。不用 `--generate-retry-handler`（会重试非幂等写）；分页由 `AdminCli.Core` 实现，重试用生成客户端的按请求选项（仅读命令）。
- **结构**：`src/AdminCli.Core`（配置/鉴权/HTTP 管道/信封与错误映射/分页/输出/退出码/只读门控）+ `src/{Qoder,Trae,WorkBuddy}.Admin.Cli`（Generated + Commands，PublishAot 目标）。命令方法是薄适配层：参数 → 生成的客户端 → 渲染器。
- **AOT 纯净**：所有 JSON 走源生成上下文（API 模型用生成的上下文，CLI 自有类型用 `AppJsonContext`）；DI 手动注册；trim/AOT 警告视为错误。命令参数只用基础类型，复杂请求体用 `--body <json|@file>`。
- **命令模型** `<cli> <resource> <action>`。ConsoleAppFramework v5 **没有 `ConsoleAppBase`**：普通 public 类 + `app.Add<T>("resource")`，`ConsoleAppContext`/`CancellationToken` 作方法参数注入。规范中每个操作标注 `x-cli-command`（命令名）与 `x-cli-access: read|write`，由脚本生成命令清单并双向校验。
- **默认只读**：全局 `--allow-write`（仅命令行，无环境变量）+ `ReadOnlyGuardFilter` 按 `context.CommandName` 校验**只读白名单**（fail-closed）。只读性按 `x-cli-access` 显式标注、**不按 HTTP 方法推断**（三家共 30+ 个 POST 读接口），缺标注时生成失败。
- **输出契约**：stdout 仅结果 JSON（解包信封后的 `data`），stderr 结构化错误（含厂商 requestId）。退出码：0 成功 / 1 内部错误 / 2 用法 / 3 网络 / 4 认证授权 / 5 被只读门控拦截 / 6 API 业务错误 / 7 批量部分成功。Trae/WorkBuddy 必须检查 HTTP 200 中的 `code`。
- **实现细节**：CAF 类型是各程序集 `internal`，过滤器等放在 `src/AdminCli.Cli.Shared/`（通过 `.props` 编进 CLI，须保留全局 `using ConsoleAppFramework;`，否则生成器 NRE）。命令类为 `internal sealed class XCommands(QoderContext qoder, CliOutput output)`，读命令传 `QoderContext.Read`（重试 3 次）、写命令传 `QoderContext.Write`。生成代码缺陷用 `partial` 钩子修补到 `SdkPatches/`。AOT 运行时包通过 `Directory.Build.targets` 固定为 `PatchedRuntimeVersion`（10.0.15，修复 GHSA-p3jp-9v83-76w9），升级 SDK 后同步调整。
- **验证**：日常 JIT 开发调试；每个 CLI 的 AOT 二进制必须跑冒烟测试（help、读命令、无 `--allow-write` 的写命令→5、错误场景→4/6、`--body` 路径），对接本地 mock 端点。

## WorkBuddy OpenAPI 要点（`docs/workbuddy-admin-openapi.yaml`）

该文档实际是「腾讯云代码助手 API」（OpenAPI 3.0.0），`info.description` 中包含大量调用约束，实现命令前应先读这部分：

- **Base URL** 因部署而异：标准版 `https://api.copilot.tencent.com/api/v1`、专享版 `https://{enterpriseId}.copilot.qq.com/api/v1`、私有化为自定义域名。CLI 需支持配置 base URL。
- **认证**：`Authorization: Bearer pt_xxx`，必须是管理后台「开放平台」创建的企业应用 API Key；个人 API Key 返回 401（连接器管理域返回 403）。
- **所有路径都带 `{enterpriseId}`**，且按企业硬隔离 —— `enterpriseId` 应作为全局配置项而非每条命令手填。
- **响应包装**：成功为 `{code: 0, msg, requestId, data}`；业务错误 `code != 0` 时 HTTP 状态可能仍是 4xx/5xx，且部分接口在 `msg` 前缀中返回字符串错误码（如 `EDITION_NOT_SUPPORTED`）；token 无效返回 `{error, error_description}`；未带 Authorization 时网关直接返回 `text/html` 的 401。错误处理需覆盖这几种形态。
- **没有 `operationId`**，`summary`/`tags` 均为中文 —— AutoSDK 生成的方法名会退化为基于路径/HTTP 方法的命名，必要时需补 `operationId` 或在生成时处理命名。
- 部分接口仅非旗舰版可用；「日志管理」(`session-logs`) 域将下线，新功能优先用「可观测」(`observability`) 域（数据限近 30 天、单次跨度 ≤ 7 天、时间参数为 Unix 秒、每页 ≤ 50 条）。

## 转换规范的来源链（Qoder / Trae 通用）

`docs/<product>/raw/*.md`（抓取的原文，权威来源）→ `docs/<product>/fragments/*.yaml`（按页面手写的规范片段，**唯一可编辑源**；`_base.yaml` 含 info/servers/security 与共享组件）→ `scripts/merge-spec.mjs` 生成 `docs/<product>-admin-openapi.yaml`（**勿直接编辑**）。官网更新时：重新抓取 → diff raw → 改对应 fragment → merge → coverage → lint。每个操作都有英文 lowerCamelCase `operationId` 与英文 tag，schema 名按域加前缀避免冲突。新增产品时在 `merge-spec.mjs` 的 `TAG_ORDER` 和 `check-coverage.mjs` 的 `EXTRACTORS` 中注册。

## Qoder OpenAPI 要点（`docs/qoder-admin-openapi.yaml`）

来源 `https://docs.qoder.com/zh/account/teams/openapi.md` 及 12 个子页面，101 个接口。
- **Base URL** `https://api.qoder.com`；组织接口前缀 `/v1/organizations/{organization_id}`，Key 与组织绑定 —— `organization_id` 应作为全局配置。`GET /v1/public/meta` 无需认证。
- **错误体** `{requestId, code, message, details}`，`code` 为**字符串**（如 `NotFound`、`OrganizationPlanCapabilityForbidden`），HTTP 状态与 code 组合不保证一致，按 code 分支。
- **分页不统一**：多数列表为 `maxResults`(≤100)/`nextToken` 游标且无 totalCount；但 AI 代码 repos 用 `page`/`per_page`，追踪列表用 `page`/`pageSize`(≤200)，席位月接口用 `pageSize`(≤500)/`pageToken`。以各操作参数为准。
- 特殊形态：AI 代码 `*/export` 返回 `text/csv`；企业市场上传为 `multipart/form-data`（`file` + JSON 字符串 `metadata`，结构见 `CreateExtensionInCollectionMetadata` / `UpdateExtensionPackageMetadata`）；`DELETE .../groups/{group_id}/members` 带 JSON 请求体。
- 业务语义：群组 `source != "manual"`（如 SCIM）只读；群组接口的 `userIds` 是用户 ID 而非组织成员 ID；`/invitations` 是"加入申请"（建模为 `JoinRequest`），与 `/members/emailInvitations` 不同；服务账号短期 Token 接口用服务账号自己的长期 Key 认证。

## Trae OpenAPI 要点（`docs/trae-admin-openapi.yaml`）

来源 `https://docs.trae.cn/llms.txt` 的「API 参考」小节（每页一个接口，共 33 个；tags：Auth/Users/Departments/Statistics/Usage/Audit）。
- **仅旗舰版**可用。Base URL `https://console.enterprise.trae.cn`（专属域名企业用自己的域名），路径前缀 `/openapi/v1/`，无企业 ID 路径参数。
- **两步鉴权**：`POST /openapi/v1/auth/token`（`app_id`/`app_secret`，无需 Bearer）→ `access_token`（默认 7200s）→ `Authorization: Bearer`。`code` 1002 表示过期需重取 —— CLI 应缓存 token 并在过期前刷新。凭据按 scope 授权，每个操作所需权限在扩展字段 `x-trae-permission`（commit/repo 贡献率接口文档写的是 `statistics`，OpenAPI 日志写的是 `audit`）。
- **响应信封** `{code:int, message, request_id, data}`，字段 snake_case。**除 429 外文档未约定错误 HTTP 状态，业务错误可能是 HTTP 200 + `code != 0`**（如设置限额部分成功返回 `code` 60110），CLI 必须检查 `code`。错误码表见 `docs/trae/raw/error-codes.md`。
- 批量写接口支持部分成功（`failed_items` / `failed_users`），`code=0` 不代表全部成功。
- 分页为 `page`/`page_size`（多数上限 500）+ `data.pagination{total,total_pages}`；部分 POST 接口的分页参数在请求体里。
- 限流：读 ≤ 5 QPS、写 ≤ 3 QPS，超限 HTTP 429 + `code` 64290 + `Retry-After`。
- `DELETE /users`、`DELETE /departments` 带 JSON 请求体。
