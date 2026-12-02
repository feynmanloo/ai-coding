#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 查询分类列表<br/>
        /// 分页查询企业分类。最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListExtensionCategoriesResponse> ListExtensionCategoriesAsync(
            string organizationId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询分类列表<br/>
        /// 分页查询企业分类。最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListExtensionCategoriesResponse>> ListExtensionCategoriesAsResponseAsync(
            string organizationId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}