#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 更新内容包<br/>
        /// 替换 Plugin 或 Skill 的内容包（`multipart/form-data`）。保留内容ID、集合、分类及下发策略；`metadata` 不能传 `categoryId` 或 `distribution`（请使用对应管理接口修改）。<br/>
        /// - `file` 和 `metadata` 为 multipart 字段；其余字段放在 `metadata` JSON 内（见 `UpdateExtensionPackageMetadata`），不是额外的 part。无参数时 `metadata` 传 `{}`。<br/>
        /// - 版本必须严格大于当前版本。Skill 省略 `version` 时主版本加 1、次版本和修订版本归零（例如 1.0.0 变为 2.0.0）；Plugin 版本来自包 manifest，不可用 metadata 覆盖。<br/>
        /// - 上传限制同“上传并发布到集合”：单文件最大 50 MiB，完整请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目。<br/>
        /// - 错误：400 包格式无效；409 版本冲突；413 超过限制；429 上传并发达到限制；503 依赖服务暂不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionPackageAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionPackageMultipartRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新内容包<br/>
        /// 替换 Plugin 或 Skill 的内容包（`multipart/form-data`）。保留内容ID、集合、分类及下发策略；`metadata` 不能传 `categoryId` 或 `distribution`（请使用对应管理接口修改）。<br/>
        /// - `file` 和 `metadata` 为 multipart 字段；其余字段放在 `metadata` JSON 内（见 `UpdateExtensionPackageMetadata`），不是额外的 part。无参数时 `metadata` 传 `{}`。<br/>
        /// - 版本必须严格大于当前版本。Skill 省略 `version` 时主版本加 1、次版本和修订版本归零（例如 1.0.0 变为 2.0.0）；Plugin 版本来自包 manifest，不可用 metadata 覆盖。<br/>
        /// - 上传限制同“上传并发布到集合”：单文件最大 50 MiB，完整请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目。<br/>
        /// - 错误：400 包格式无效；409 版本冲突；413 超过限制；429 上传并发达到限制；503 依赖服务暂不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> UpdateExtensionPackageAsResponseAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionPackageMultipartRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新内容包<br/>
        /// 替换 Plugin 或 Skill 的内容包（`multipart/form-data`）。保留内容ID、集合、分类及下发策略；`metadata` 不能传 `categoryId` 或 `distribution`（请使用对应管理接口修改）。<br/>
        /// - `file` 和 `metadata` 为 multipart 字段；其余字段放在 `metadata` JSON 内（见 `UpdateExtensionPackageMetadata`），不是额外的 part。无参数时 `metadata` 传 `{}`。<br/>
        /// - 版本必须严格大于当前版本。Skill 省略 `version` 时主版本加 1、次版本和修订版本归零（例如 1.0.0 变为 2.0.0）；Plugin 版本来自包 manifest，不可用 metadata 覆盖。<br/>
        /// - 上传限制同“上传并发布到集合”：单文件最大 50 MiB，完整请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目。<br/>
        /// - 错误：400 包格式无效；409 版本冲突；413 超过限制；429 上传并发达到限制；503 依赖服务暂不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="file">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded UpdateExtensionPackageMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionPackageAsync(
            string organizationId,
            string extensionId,
            byte[] file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新内容包<br/>
        /// 替换 Plugin 或 Skill 的内容包（`multipart/form-data`）。保留内容ID、集合、分类及下发策略；`metadata` 不能传 `categoryId` 或 `distribution`（请使用对应管理接口修改）。<br/>
        /// - `file` 和 `metadata` 为 multipart 字段；其余字段放在 `metadata` JSON 内（见 `UpdateExtensionPackageMetadata`），不是额外的 part。无参数时 `metadata` 传 `{}`。<br/>
        /// - 版本必须严格大于当前版本。Skill 省略 `version` 时主版本加 1、次版本和修订版本归零（例如 1.0.0 变为 2.0.0）；Plugin 版本来自包 manifest，不可用 metadata 覆盖。<br/>
        /// - 上传限制同“上传并发布到集合”：单文件最大 50 MiB，完整请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目。<br/>
        /// - 错误：400 包格式无效；409 版本冲突；413 超过限制；429 上传并发达到限制；503 依赖服务暂不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="file">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded UpdateExtensionPackageMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionPackageAsync(
            string organizationId,
            string extensionId,
            global::System.IO.Stream file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新内容包<br/>
        /// 替换 Plugin 或 Skill 的内容包（`multipart/form-data`）。保留内容ID、集合、分类及下发策略；`metadata` 不能传 `categoryId` 或 `distribution`（请使用对应管理接口修改）。<br/>
        /// - `file` 和 `metadata` 为 multipart 字段；其余字段放在 `metadata` JSON 内（见 `UpdateExtensionPackageMetadata`），不是额外的 part。无参数时 `metadata` 传 `{}`。<br/>
        /// - 版本必须严格大于当前版本。Skill 省略 `version` 时主版本加 1、次版本和修订版本归零（例如 1.0.0 变为 2.0.0）；Plugin 版本来自包 manifest，不可用 metadata 覆盖。<br/>
        /// - 上传限制同“上传并发布到集合”：单文件最大 50 MiB，完整请求最大 51 MiB，ZIP 展开最大 256 MiB、最多 10,000 个条目。<br/>
        /// - 错误：400 包格式无效；409 版本冲突；413 超过限制；429 上传并发达到限制；503 依赖服务暂不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="file">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个替换 ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded UpdateExtensionPackageMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> UpdateExtensionPackageAsResponseAsync(
            string organizationId,
            string extensionId,
            global::System.IO.Stream file,
            string filename,
            string metadata,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}