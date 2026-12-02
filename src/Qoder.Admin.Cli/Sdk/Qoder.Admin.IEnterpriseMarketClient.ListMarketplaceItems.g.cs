#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 查询可导入的公共市场内容<br/>
        /// 按目标集合类型查询公共市场候选内容，检查 `status`、`reason` 及 `existingExtensionId` 后再决定是否导入。最后一页明确返回 `nextToken: ""`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListMarketplaceItemsResponse> ListMarketplaceItemsAsync(
            string organizationId,
            string collectionId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询可导入的公共市场内容<br/>
        /// 按目标集合类型查询公共市场候选内容，检查 `status`、`reason` 及 `existingExtensionId` 后再决定是否导入。最后一页明确返回 `nextToken: ""`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListMarketplaceItemsResponse>> ListMarketplaceItemsAsResponseAsync(
            string organizationId,
            string collectionId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}