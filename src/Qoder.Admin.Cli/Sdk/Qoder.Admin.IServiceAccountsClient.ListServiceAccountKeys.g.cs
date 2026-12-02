#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 列出长期 Key<br/>
        /// 分页列出服务账号的长期 Key。使用组织 API Key 认证。<br/>
        /// - 列表不返回明文 `token`，仅返回脱敏的 `tokenDisplay`。<br/>
        /// - 是否继续分页以 `nextToken` 是否存在为准；最后一页可以包含数据。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="status"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountKeysResponse> ListServiceAccountKeysAsync(
            string organizationId,
            string serviceAccountId,
            global::Qoder.Admin.ListServiceAccountKeysStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出长期 Key<br/>
        /// 分页列出服务账号的长期 Key。使用组织 API Key 认证。<br/>
        /// - 列表不返回明文 `token`，仅返回脱敏的 `tokenDisplay`。<br/>
        /// - 是否继续分页以 `nextToken` 是否存在为准；最后一页可以包含数据。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="status"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountKeysResponse>> ListServiceAccountKeysAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            global::Qoder.Admin.ListServiceAccountKeysStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}