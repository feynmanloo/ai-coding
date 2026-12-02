#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 查询内容变更日志<br/>
        /// 分页查询内容的变更日志。最后一页明确返回 `nextToken: ""`。
        /// </summary>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListExtensionChangelogsResponse> ListExtensionChangelogsAsync(
            string organizationId,
            string extensionId,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询内容变更日志<br/>
        /// 分页查询内容的变更日志。最后一页明确返回 `nextToken: ""`。
        /// </summary>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListExtensionChangelogsResponse>> ListExtensionChangelogsAsResponseAsync(
            string organizationId,
            string extensionId,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}