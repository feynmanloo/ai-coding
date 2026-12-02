#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 查询集合列表<br/>
        /// 分页查询企业专属市场中的集合。组织需已开通企业专属市场能力。<br/>
        /// - 最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。<br/>
        /// - 下一页须沿用相同组织、路径、筛选参数和页大小，仅替换 `nextToken`；不要解析或自行构造游标；分页不保证快照一致性。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="type"></param>
        /// <param name="product"></param>
        /// <param name="visibilityScope"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListExtensionCollectionsResponse> ListExtensionCollectionsAsync(
            string organizationId,
            string? keyword = default,
            global::Qoder.Admin.ListExtensionCollectionsType? type = default,
            global::Qoder.Admin.ListExtensionCollectionsProduct? product = default,
            global::Qoder.Admin.ListExtensionCollectionsVisibilityScope? visibilityScope = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询集合列表<br/>
        /// 分页查询企业专属市场中的集合。组织需已开通企业专属市场能力。<br/>
        /// - 最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。<br/>
        /// - 下一页须沿用相同组织、路径、筛选参数和页大小，仅替换 `nextToken`；不要解析或自行构造游标；分页不保证快照一致性。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="type"></param>
        /// <param name="product"></param>
        /// <param name="visibilityScope"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListExtensionCollectionsResponse>> ListExtensionCollectionsAsResponseAsync(
            string organizationId,
            string? keyword = default,
            global::Qoder.Admin.ListExtensionCollectionsType? type = default,
            global::Qoder.Admin.ListExtensionCollectionsProduct? product = default,
            global::Qoder.Admin.ListExtensionCollectionsVisibilityScope? visibilityScope = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}