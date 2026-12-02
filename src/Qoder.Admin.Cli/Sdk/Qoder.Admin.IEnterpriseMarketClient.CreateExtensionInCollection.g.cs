#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 上传并发布到集合<br/>
        /// 上传一个 Plugin 或 Skill ZIP 并发布到指定集合（`multipart/form-data`，由 HTTP 客户端生成 boundary）。<br/>
        /// - 每次仅允许一个 `file` part 和一个 `metadata` part；其余字段放在 `metadata` JSON 内（见 `CreateExtensionInCollectionMetadata`），不是额外的 part。`metadata` part 的 Content-Type 必须为 `application/json`；无参数时传 `{}`。<br/>
        /// - 目标集合类型必须与包匹配；Connector 使用 JSON 注册接口（createConnectorInCollection）。无需单独申请上传地址或上传到对象存储。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`，不会自动全员下发。<br/>
        /// - 上传限制：每次仅一个 ZIP，包含一个独立 Plugin 或 Skill（Plugin 内可含多个子 Skill）；单文件最大 50 MiB，完整 multipart 请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目；不接受路径穿越、符号链接、损坏包或包含多个独立内容的批量包。<br/>
        /// - ZIP 结构：独立 Skill 必须恰好包含一个顶层目录（目录名即 Skill 名称），目录内有大小写一致的唯一 `SKILL.md`，且不能包含 `.qoder-plugin/plugin.json`；Plugin 必须包含唯一的 `.qoder-plugin/plugin.json`（位于 ZIP 根目录或统一的一层顶层目录下），其 `name`/`version` 提供 Plugin 名称和版本。<br/>
        /// - 错误：400 包格式或类型无效；409 名称或版本冲突；413 上传请求或文件超过限制；429 上传并发达到限制；503 上传依赖失败（DEPENDENCY_UNAVAILABLE）。<br/>
        /// - 响应丢失或超时后，先查询资源确认结果，再决定是否重试（注意自动版本生成）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> CreateExtensionInCollectionAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.CreateExtensionInCollectionMultipartRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传并发布到集合<br/>
        /// 上传一个 Plugin 或 Skill ZIP 并发布到指定集合（`multipart/form-data`，由 HTTP 客户端生成 boundary）。<br/>
        /// - 每次仅允许一个 `file` part 和一个 `metadata` part；其余字段放在 `metadata` JSON 内（见 `CreateExtensionInCollectionMetadata`），不是额外的 part。`metadata` part 的 Content-Type 必须为 `application/json`；无参数时传 `{}`。<br/>
        /// - 目标集合类型必须与包匹配；Connector 使用 JSON 注册接口（createConnectorInCollection）。无需单独申请上传地址或上传到对象存储。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`，不会自动全员下发。<br/>
        /// - 上传限制：每次仅一个 ZIP，包含一个独立 Plugin 或 Skill（Plugin 内可含多个子 Skill）；单文件最大 50 MiB，完整 multipart 请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目；不接受路径穿越、符号链接、损坏包或包含多个独立内容的批量包。<br/>
        /// - ZIP 结构：独立 Skill 必须恰好包含一个顶层目录（目录名即 Skill 名称），目录内有大小写一致的唯一 `SKILL.md`，且不能包含 `.qoder-plugin/plugin.json`；Plugin 必须包含唯一的 `.qoder-plugin/plugin.json`（位于 ZIP 根目录或统一的一层顶层目录下），其 `name`/`version` 提供 Plugin 名称和版本。<br/>
        /// - 错误：400 包格式或类型无效；409 名称或版本冲突；413 上传请求或文件超过限制；429 上传并发达到限制；503 上传依赖失败（DEPENDENCY_UNAVAILABLE）。<br/>
        /// - 响应丢失或超时后，先查询资源确认结果，再决定是否重试（注意自动版本生成）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> CreateExtensionInCollectionAsResponseAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.CreateExtensionInCollectionMultipartRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传并发布到集合<br/>
        /// 上传一个 Plugin 或 Skill ZIP 并发布到指定集合（`multipart/form-data`，由 HTTP 客户端生成 boundary）。<br/>
        /// - 每次仅允许一个 `file` part 和一个 `metadata` part；其余字段放在 `metadata` JSON 内（见 `CreateExtensionInCollectionMetadata`），不是额外的 part。`metadata` part 的 Content-Type 必须为 `application/json`；无参数时传 `{}`。<br/>
        /// - 目标集合类型必须与包匹配；Connector 使用 JSON 注册接口（createConnectorInCollection）。无需单独申请上传地址或上传到对象存储。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`，不会自动全员下发。<br/>
        /// - 上传限制：每次仅一个 ZIP，包含一个独立 Plugin 或 Skill（Plugin 内可含多个子 Skill）；单文件最大 50 MiB，完整 multipart 请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目；不接受路径穿越、符号链接、损坏包或包含多个独立内容的批量包。<br/>
        /// - ZIP 结构：独立 Skill 必须恰好包含一个顶层目录（目录名即 Skill 名称），目录内有大小写一致的唯一 `SKILL.md`，且不能包含 `.qoder-plugin/plugin.json`；Plugin 必须包含唯一的 `.qoder-plugin/plugin.json`（位于 ZIP 根目录或统一的一层顶层目录下），其 `name`/`version` 提供 Plugin 名称和版本。<br/>
        /// - 错误：400 包格式或类型无效；409 名称或版本冲突；413 上传请求或文件超过限制；429 上传并发达到限制；503 上传依赖失败（DEPENDENCY_UNAVAILABLE）。<br/>
        /// - 响应丢失或超时后，先查询资源确认结果，再决定是否重试（注意自动版本生成）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="file">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded CreateExtensionInCollectionMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> CreateExtensionInCollectionAsync(
            string organizationId,
            string collectionId,
            byte[] file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 上传并发布到集合<br/>
        /// 上传一个 Plugin 或 Skill ZIP 并发布到指定集合（`multipart/form-data`，由 HTTP 客户端生成 boundary）。<br/>
        /// - 每次仅允许一个 `file` part 和一个 `metadata` part；其余字段放在 `metadata` JSON 内（见 `CreateExtensionInCollectionMetadata`），不是额外的 part。`metadata` part 的 Content-Type 必须为 `application/json`；无参数时传 `{}`。<br/>
        /// - 目标集合类型必须与包匹配；Connector 使用 JSON 注册接口（createConnectorInCollection）。无需单独申请上传地址或上传到对象存储。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`，不会自动全员下发。<br/>
        /// - 上传限制：每次仅一个 ZIP，包含一个独立 Plugin 或 Skill（Plugin 内可含多个子 Skill）；单文件最大 50 MiB，完整 multipart 请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目；不接受路径穿越、符号链接、损坏包或包含多个独立内容的批量包。<br/>
        /// - ZIP 结构：独立 Skill 必须恰好包含一个顶层目录（目录名即 Skill 名称），目录内有大小写一致的唯一 `SKILL.md`，且不能包含 `.qoder-plugin/plugin.json`；Plugin 必须包含唯一的 `.qoder-plugin/plugin.json`（位于 ZIP 根目录或统一的一层顶层目录下），其 `name`/`version` 提供 Plugin 名称和版本。<br/>
        /// - 错误：400 包格式或类型无效；409 名称或版本冲突；413 上传请求或文件超过限制；429 上传并发达到限制；503 上传依赖失败（DEPENDENCY_UNAVAILABLE）。<br/>
        /// - 响应丢失或超时后，先查询资源确认结果，再决定是否重试（注意自动版本生成）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="file">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded CreateExtensionInCollectionMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> CreateExtensionInCollectionAsync(
            string organizationId,
            string collectionId,
            global::System.IO.Stream file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传并发布到集合<br/>
        /// 上传一个 Plugin 或 Skill ZIP 并发布到指定集合（`multipart/form-data`，由 HTTP 客户端生成 boundary）。<br/>
        /// - 每次仅允许一个 `file` part 和一个 `metadata` part；其余字段放在 `metadata` JSON 内（见 `CreateExtensionInCollectionMetadata`），不是额外的 part。`metadata` part 的 Content-Type 必须为 `application/json`；无参数时传 `{}`。<br/>
        /// - 目标集合类型必须与包匹配；Connector 使用 JSON 注册接口（createConnectorInCollection）。无需单独申请上传地址或上传到对象存储。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`，不会自动全员下发。<br/>
        /// - 上传限制：每次仅一个 ZIP，包含一个独立 Plugin 或 Skill（Plugin 内可含多个子 Skill）；单文件最大 50 MiB，完整 multipart 请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目；不接受路径穿越、符号链接、损坏包或包含多个独立内容的批量包。<br/>
        /// - ZIP 结构：独立 Skill 必须恰好包含一个顶层目录（目录名即 Skill 名称），目录内有大小写一致的唯一 `SKILL.md`，且不能包含 `.qoder-plugin/plugin.json`；Plugin 必须包含唯一的 `.qoder-plugin/plugin.json`（位于 ZIP 根目录或统一的一层顶层目录下），其 `name`/`version` 提供 Plugin 名称和版本。<br/>
        /// - 错误：400 包格式或类型无效；409 名称或版本冲突；413 上传请求或文件超过限制；429 上传并发达到限制；503 上传依赖失败（DEPENDENCY_UNAVAILABLE）。<br/>
        /// - 响应丢失或超时后，先查询资源确认结果，再决定是否重试（注意自动版本生成）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="file">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded CreateExtensionInCollectionMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> CreateExtensionInCollectionAsResponseAsync(
            string organizationId,
            string collectionId,
            global::System.IO.Stream file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}