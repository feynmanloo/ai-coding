# 设计原则（trae / qoder / workbuddy admin CLI）

适用于 `trae-admin-cli`、`qoder-admin-cli`、`workbuddy-admin-cli`。目标用户是 **Agent**（配合 SKILL 使用），其次才是人。技术栈：.NET 10 + Native AOT + AutoSDK（0.34.x）+ ConsoleAppFramework（v5，当前 5.8.x）。

> 本文中的库行为均已对照当前版本的官方 README 核实；与网上常见说法不一致之处单独标注「⚠️ 纠正」。

---

## 1. 代码生成：AutoSDK CLI 预生成（不用 Source Generator）

**决策**：用 `autosdk generate` 把客户端生成到各 CLI 项目的 `Sdk/` 目录并提交到仓库；规范变更后用 `scripts/generate-sdk.sh <product>` 重新生成。

- AutoSDK README：「CLI generates Trimming/NativeAOT compatible code by default」。生成物自带 `JsonSerializerContext`（Qoder 为 340 个类型），已验证 Qoder/Trae 生成代码在 `IsAotCompatible=true` 下 **0 警告 0 错误**。
- 「Models + CLI 双项目拆分」与 `AutoSDK_GenerateSdk` / `AutoSDK_JsonSerializerContext` 配置**只适用于 Source Generator 模式**（两个源生成器互相看不见生成的类型）。预生成模式下不需要，因此**每个产品一个项目**。
- 好处：规范变更体现在 git diff 中可审查；生成问题在生成脚本阶段暴露，而不是在每次 build 时。
- `Sdk/` 下的文件**禁止手改**；需要调整时改规范片段（`docs/<product>/fragments/`）、生成参数或生成脚本的后处理。生成代码的缺陷用 `partial` 钩子在 `SdkPatches/` 中修补（如 multipart 各 part 的 Content-Type）。
- ⚠️ 生成的客户端把路径参数**原样**插进 URL（`a/b`、`..` 会命中其他端点）。生成脚本用 `scripts/escape-sdk-paths.mjs` 把每个路径模板改为经过 `AdminCli.Core.Http.PathSegment.Escape`（转义，并拒绝空值、`.`、`..`）。命令代码不要再自行转义。
- 生成时固定参数（命名空间 `<Product>.Admin`、`--targetFramework net10.0`、方法命名 `OperationId`），写在生成脚本里，不靠记忆。

### AutoSDK 的功能边界

- ⚠️ 纠正：README 中「intentionally ignored: pagination, retries, globals, server selection」指的是**第三方厂商扩展元数据**（如 `x-speakeasy-pagination`），不是 AutoSDK 本身没有这些能力。AutoSDK 提供 `--generate-pageable-helpers`、`--generate-retry-handler` 等可选项。
- **分页**：不依赖 AutoSDK。它的游标自动识别不包含 Qoder 的 `nextToken`，三家分页风格又各不相同（Qoder `maxResults`/`nextToken`，Trae `page`/`page_size`（部分在请求体里），WorkBuddy 另有约定）。在共享库中写显式的翻页循环，CLI 提供 `--all` / `--max-items`。
- **重试**：**不用** `--generate-retry-handler`（会重试所有方法，对非幂等写操作有重复执行风险）。生成的客户端自带按请求的重试选项 `AutoSDKRequestOptions.Retry`（默认 `MaxAttempts = 1`；重试 408/429/5xx，遵守 `Retry-After`）：**读命令**传 `MaxAttempts = 3`（Qoder 为 `QoderContext.Read`），**写命令**不重试（`QoderContext.Write`）。
- **服务器选择/鉴权**：base URL 和凭据在运行时由配置注入（三家都存在专属域名/私有化部署），不依赖规范中的 `servers`。
- AutoSDK 对不支持的规范关键字会报错。每次改动规范片段后都要跑一遍 merge → coverage → lint → generate → build（见 CLAUDE.md 命令）。

## 2. 项目结构

```
src/
  AdminCli.Core/          纯类库（不依赖 CAF）：退出码、异常与映射、输出、--body 读取、分页器、
                          只读策略、路径转义、AppJsonContext
  AdminCli.Cli.Shared/    共享源码（.props 编进每个 CLI）：过滤器、全局选项接口、清单检查、cli-schema
  Qoder.Admin.Cli/        Sdk/（AutoSDK 产物）+ SdkPatches/ + Manifest/ + Commands/ + Program.cs   ← PublishAot 目标
  Trae.Admin.Cli/
  WorkBuddy.Admin.Cli/
tests/
  AdminCli.Core.Tests/    JIT 单元测试
  smoke/                  针对 AOT 二进制的冒烟脚本
```

- 三个 CLI 只在「生成的客户端 + 命令定义 + 产品特有的鉴权/信封处理」上不同，其余全部放在 Core 或共享源码层。
- ⚠️ ConsoleAppFramework 的运行时类型（`ConsoleAppFilter`、`ConsoleAppContext`、`ConsoleApp`）由源生成器以 `internal` 注入**每个**程序集，因此过滤器不能放进编译好的库，只能作为共享源码。共享 props 必须带全局 `using ConsoleAppFramework;`，否则使用 `ConfigureGlobalOptions` 时生成器会崩溃（CS8785 NullReferenceException）。
- 通用 MSBuild 设置（`net10.0`、`Nullable`、`IsAotCompatible`、trim/AOT 分析器、把 IL 警告当错误）放在 `Directory.Build.props`。

## 3. JSON 序列化

Native AOT 禁用了 System.Text.Json 的反射回退，所有序列化路径都必须挂上源生成上下文：

1. **API 模型**：使用 AutoSDK 生成的上下文（预生成模式下自动接好，无需配置）。
2. **CLI 自有类型**（输出信封、错误对象、配置文件、token 缓存）：在 Core 中声明 `AppJsonContext`，用 `[JsonSerializable]` 逐个列出。输出 API DTO 时使用 AutoSDK 生成的上下文对应的 `JsonTypeInfo`，**禁止**调用不带 `JsonTypeInfo`/上下文参数的 `JsonSerializer` 重载。
3. **ConsoleAppFramework 对象参数**：命令参数原则上只用基础类型（string、数值、bool、enum、数组）。复杂请求体通过 `--body <json|@file>` 传入，再用生成的 `JsonTypeInfo` 反序列化。只有在确实使用对象参数时，才在 `Run` 之前设置 `ConsoleApp.JsonSerializerOptions = AppJsonContext.Default.Options`。

## 4. 命令模型：`<cli> <resource> <action>`

OpenAPI 是扁平的端点集合，CLI 应该是面向任务的命令树。不要把 operationId 机械地平铺成顶层命令。

- 资源层对应规范 tag 或领域名词（`members`、`groups`、`departments`、`usage`…），动作层用统一动词：`list` / `get` / `create` / `update` / `delete`，再加上领域动词（`invite`、`revoke`、`archive`、`assign`…）。
- ⚠️ 纠正：ConsoleAppFramework v5 **已移除 `ConsoleAppBase`**，命令类是普通的 `public` 类，**不需要**继承任何基类。分组方式：
  - `app.Add<MembersCommands>("members")`：类中方法成为 `members <method>`（推荐；注册在 `Program.cs` 里一目了然）；
  - 或在类上标 `[RegisterCommands("members")]`；
  - v5 **支持**用空格分隔的多级路径（`app.Add("members quota get", ...)`），层级不限。
  - `ConsoleAppContext` 和 `CancellationToken` 直接作为方法参数注入；服务通过构造函数注入（见第 5 节）。
  - 全局选项必须写在命令路径**之后**（`qoder-admin-cli members delete --member-id x --allow-write`）。
  - 数组选项只接受逗号分隔（`--user-ids a,b`）；重复传同一选项只保留最后一个。
  - 帮助在命令体内（过滤器之后）打印；对带必填参数的命令不传任何参数时，框架打印帮助并返回 0。
- **规范是命令映射的唯一事实来源**：每个操作都标注
  - `x-cli-command: "members list"`：对应的 CLI 命令名（有意不暴露的操作标为 `null` 并在 description 中说明原因，例如 Trae 的 `auth/token` 由 Core 内部调用）；
  - `x-cli-access: read | write`（见第 6 节）。

  生成脚本据此产出 `CommandManifest.g.cs`。Debug 构建启动时用 `app.GetCliSchema()`（`ConsoleAppFramework.CliSchema`）双向校验「已注册命令 = 规范命令 + 本地命令 + 共享命令」；`cli-schema` 命令以 JSON 输出全部命令与选项，供 SKILL 生成。
- 帮助文本来自命令方法的 XML 注释（ConsoleAppFramework 会用它生成 `--help`），内容取自规范的 summary/description。SKILL 也以 `--help` 输出为依据。
- **WorkBuddy** 的官方规范没有 operationId（summary 和 tag 都是中文）。官方文件保持原样，另建一份标注文件（按 method+path 补充 `operationId`、英文 tag、`x-cli-*`），由脚本合并出供生成使用的规范。具体在实现 WorkBuddy 时落地。

## 5. CLI 是薄适配层

命令方法只做三件事：**解析参数 → 调用生成的客户端 → 交给渲染器输出**。

- 放在 Core 的横切逻辑：鉴权（含 Trae 的 token 获取与缓存）、重试和限流、信封解包、错误到退出码的映射、分页、输出。
- 不要在命令之上叠加 Mediator 之类的中间层。中间件只用 ConsoleAppFramework 的 filter。
- DI：不引入 `Microsoft.Extensions.DependencyInjection`（CAF 带上下文的 `ConfigureServices` 重载依赖 M.E.Configuration）。共享源码中的 `CliServiceProvider` 手动注册懒加载单例，赋给 `ConsoleApp.ServiceProvider`；全局选项在命令执行时经 `CliInvocation` 惰性读取。禁止程序集扫描式注册。

## 6. 默认只读（安全核心）

缺省参数下 CLI 只允许读操作，写操作必须显式传入全局选项 `--allow-write`。

**机制**：`ConfigureGlobalOptions` 注册 `--allow-write`（bool），全局过滤器 `ReadOnlyGuardFilter` 在路由完成后检查 `context.CommandName`。整个机制在 ConsoleAppFramework 的源生成管线内完成，不涉及反射。

```csharp
app.ConfigureGlobalOptions((ref builder) =>
{
    var allowWrite = builder.AddGlobalOption<bool>("--allow-write", "启用写操作（默认只读）。会修改企业数据，请谨慎使用。");
    // ... --output、--profile 等其他全局选项
    return new GlobalOptions(allowWrite /*, ...*/);
});
app.UseFilter<ReadOnlyGuardFilter>();
```

**必须遵守的规则**：

1. **按操作显式标注，不按 HTTP 方法推断**。三份规范里大量读操作使用 POST：Qoder 2 个、Trae 13 个（如 `batchGetUsers`、`getUserAiMetrics`、`queryUserUsageQuota`）、WorkBuddy 约 15 个（Trace 查询、指标查询等）。按方法推断会把它们误判为写操作。因此每个操作都必须带 `x-cli-access`，缺失时生成脚本**报错**，而不是回退到按方法判断。
   - 签发凭据类操作（如 Qoder 的 `createServiceAccountToken`、密钥轮换）标为 `write`。
   - 用 POST 实现的「查询式」接口也要读描述确认没有副作用：Qoder 的 `resolveBillingGroups` 名为 resolve，实际会移动成员归属，标为 `write`。
2. **失败即关闭（fail-closed）**：生成的是**只读命令白名单**（`ReadCommands`），而不是写命令黑名单。不在白名单中的命令（新增后忘了标注，或手写的本地命令）一律视为写操作。只读的本地命令（如 `config show`、`auth status`）在 Core 中显式加入白名单。
3. 被拦截时返回退出码 **5**，错误信息同时给出命令名和解锁方式：`命令 'members delete' 是写操作，默认被禁止；如确需执行，请显式传入 --allow-write。`
4. 写命令的 `--help` 必须可用：过滤器发现 `-h`/`--help` 时放行，但同时把本次调用标记为「禁止调用 API」（`CliInvocation.BlockApi`），产品上下文创建客户端前检查（`ThrowIfApiBlocked`）。这样即使 `--help` 被当作选项值吃掉、框架没有显示帮助，命令也到不了 API（fail-closed）。
5. `--allow-write` **只能**通过命令行传入，不提供环境变量或配置文件开关，以免 Agent 一次性永久解锁。SKILL 中要求 Agent 执行写操作前先征得用户确认。

## 7. 输出与退出码契约

- **stdout 只输出结果数据，默认 JSON**（使用源生成序列化，不带 ANSI 颜色）。默认输出解包后的 `data`（Trae/WorkBuddy 的信封由 Core 剥离），结构稳定；`--output table` 留给人类使用，按需实现。
- **stderr 输出结构化错误**：`{"error":{"exitCode":..,"httpStatus":..,"code":..,"message":..,"requestId":..}}`，并保留厂商的 `requestId` 便于排查。
- **业务错误判定**：Trae 和 WorkBuddy 的 HTTP 200 响应也可能是 `code != 0`，Core 必须检查 `code`。Qoder 以非 2xx 状态加字符串 `code` 表示错误。

| 退出码 | 含义 |
|---|---|
| 0 | 成功 |
| 1 | 未预期的内部错误 |
| 2 | 用法或参数错误（未知命令、缺少必填选项、`--body` JSON 无效） |
| 3 | 网络或传输错误（`HttpRequestException`、超时） |
| 4 | 认证或授权失败（HTTP 401/403、Trae 1001/1002/30017、WorkBuddy 401/403） |
| 5 | 写操作被只读门控拦截 |
| 6 | API 业务错误（其余非 2xx 或 `code != 0`，如参数校验失败、资源不存在） |
| 7 | 批量操作部分成功（存在 `failed_items` / `failed_users` 等）；结果仍输出到 stdout |

退出码不超过 125（126/127/128+N 被 shell 保留）。ConsoleAppFramework 遇到未处理异常时默认返回 1，因此由全局过滤器把异常类型映射为上表中的退出码。参数绑定失败时框架抛出 `ArgumentParseFailedException`，由 `ErrorHandlingFilter` 映射为 2。

## 8. AOT 开发与验证流程

- **日常开发用 JIT**（`dotnet run`、单元测试），调试体验完整。
- AOT 进程无法用托管调试器查看变量，所以验证要前置：**每个 CLI 发布 AOT 二进制后都必须跑冒烟测试**，至少覆盖：
  1. `--help`、`--version`、某个资源的 `--help`；
  2. 一个读命令（对接本地 mock HTTP 端点）：输出 JSON 且退出码为 0；
  3. 一个写命令不带 `--allow-write`：退出码为 5；带上后能真正发出请求；
  4. 一个错误场景（mock 返回 401 或 `code != 0`）：退出码为 4 或 6，stderr 输出结构化错误；
  5. 一个使用 `--body` 的命令（覆盖请求体的反序列化路径）。
- JIT 下能跑不等于 AOT 下能跑：漏注册的 JSON 类型在 JIT 下会悄悄回退到反射。因此 trim/AOT 警告一律当作错误处理。
- 可选：用 ConsoleAppFramework 推荐的 `RunStrategy=ColdStart WarmupCount=0` 对比 JIT 与 AOT 的冷启动时间和二进制体积。
