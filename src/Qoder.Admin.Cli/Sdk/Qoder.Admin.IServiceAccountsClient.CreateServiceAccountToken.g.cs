#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 签发短期 Token<br/>
        /// 使用长期 Key 签发短期 Service Account Token。<br/>
        /// **认证**：本接口不使用组织 API Key，而是使用路径所指服务账号自己的有效长期 Service Account Key（`Authorization: Bearer &lt;service_account_key&gt;`）。Qoder 校验长期 Key 的所属账号、状态、权限范围和有效期后签发 Token；调用方不是目标服务账号自己的长期 Key 时返回 `403 Forbidden`。<br/>
        /// - 请求体必须提供 `scope`，且必须是来源 Key Scopes 的子集；省略 `expirationSeconds`（或传 `0`）时默认签发有效期为 3,600 秒的 Token。<br/>
        /// - 请求体只接受 `scope`、`expirationSeconds`、`customId` 三个字段；未知字段、显式 `null` 和错误类型均会被拒绝。<br/>
        /// - 成功响应包含 `Cache-Control: no-store` 和 `Pragma: no-cache`。<br/>
        /// - 非幂等操作，每次成功调用都会签发新的 Token。应用应直接使用 `accessToken`，不依赖其内部结构，也不将其写入日志。<br/>
        /// - 长期 Key 吊销或账号归档后，已签发的 Token 可能在网关凭证状态缓存刷新前继续被接受；若 Token 自身先过期，则更早失效。请勿假设 Token 即时失效。<br/>
        /// - Token 签发服务或下游依赖不可用时返回 `503`（`InternalError` 或下游业务错误码）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateServiceAccountTokenResponse> CreateServiceAccountTokenAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.CreateServiceAccountTokenRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 签发短期 Token<br/>
        /// 使用长期 Key 签发短期 Service Account Token。<br/>
        /// **认证**：本接口不使用组织 API Key，而是使用路径所指服务账号自己的有效长期 Service Account Key（`Authorization: Bearer &lt;service_account_key&gt;`）。Qoder 校验长期 Key 的所属账号、状态、权限范围和有效期后签发 Token；调用方不是目标服务账号自己的长期 Key 时返回 `403 Forbidden`。<br/>
        /// - 请求体必须提供 `scope`，且必须是来源 Key Scopes 的子集；省略 `expirationSeconds`（或传 `0`）时默认签发有效期为 3,600 秒的 Token。<br/>
        /// - 请求体只接受 `scope`、`expirationSeconds`、`customId` 三个字段；未知字段、显式 `null` 和错误类型均会被拒绝。<br/>
        /// - 成功响应包含 `Cache-Control: no-store` 和 `Pragma: no-cache`。<br/>
        /// - 非幂等操作，每次成功调用都会签发新的 Token。应用应直接使用 `accessToken`，不依赖其内部结构，也不将其写入日志。<br/>
        /// - 长期 Key 吊销或账号归档后，已签发的 Token 可能在网关凭证状态缓存刷新前继续被接受；若 Token 自身先过期，则更早失效。请勿假设 Token 即时失效。<br/>
        /// - Token 签发服务或下游依赖不可用时返回 `503`（`InternalError` 或下游业务错误码）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.CreateServiceAccountTokenResponse>> CreateServiceAccountTokenAsResponseAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.CreateServiceAccountTokenRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 签发短期 Token<br/>
        /// 使用长期 Key 签发短期 Service Account Token。<br/>
        /// **认证**：本接口不使用组织 API Key，而是使用路径所指服务账号自己的有效长期 Service Account Key（`Authorization: Bearer &lt;service_account_key&gt;`）。Qoder 校验长期 Key 的所属账号、状态、权限范围和有效期后签发 Token；调用方不是目标服务账号自己的长期 Key 时返回 `403 Forbidden`。<br/>
        /// - 请求体必须提供 `scope`，且必须是来源 Key Scopes 的子集；省略 `expirationSeconds`（或传 `0`）时默认签发有效期为 3,600 秒的 Token。<br/>
        /// - 请求体只接受 `scope`、`expirationSeconds`、`customId` 三个字段；未知字段、显式 `null` 和错误类型均会被拒绝。<br/>
        /// - 成功响应包含 `Cache-Control: no-store` 和 `Pragma: no-cache`。<br/>
        /// - 非幂等操作，每次成功调用都会签发新的 Token。应用应直接使用 `accessToken`，不依赖其内部结构，也不将其写入日志。<br/>
        /// - 长期 Key 吊销或账号归档后，已签发的 Token 可能在网关凭证状态缓存刷新前继续被接受；若 Token 自身先过期，则更早失效。请勿假设 Token 即时失效。<br/>
        /// - Token 签发服务或下游依赖不可用时返回 `503`（`InternalError` 或下游业务错误码）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="scope">
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认，且必须是来源 Key Scopes 的子集；总长度最多 2,048 个字符，最多 20 个不同 Scope，每个最多 100 个字符。
        /// </param>
        /// <param name="expirationSeconds">
        /// Token 有效期（秒）。`0` 或省略时使用 3,600 秒；可设置为 1 至 43,200 秒，且不会超过来源 Key 的剩余有效期。<br/>
        /// Default Value: 3600
        /// </param>
        /// <param name="customId">
        /// 1 至 128 个 ASCII 字符，用于审计归因；首字符必须是字母或数字，其余字符可包含字母、数字及 `._:/@+-`。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateServiceAccountTokenResponse> CreateServiceAccountTokenAsync(
            string organizationId,
            string serviceAccountId,
            string scope,
            int? expirationSeconds = default,
            string? customId = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}