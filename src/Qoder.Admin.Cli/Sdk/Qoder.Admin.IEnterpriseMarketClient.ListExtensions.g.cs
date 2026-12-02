#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 查询内容列表<br/>
        /// 分页查询企业内容（Plugin、Skill、Connector）。<br/>
        /// - 最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。<br/>
        /// - 下一页须沿用相同筛选参数和页大小，仅替换 `nextToken`。
        /// </summary>
        /// <param name="collectionId"></param>
        /// <param name="keyword"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <param name="scope"></param>
        /// <param name="contains"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListExtensionsResponse> ListExtensionsAsync(
            string organizationId,
            string? collectionId = default,
            string? keyword = default,
            global::Qoder.Admin.ListExtensionsType? type = default,
            global::Qoder.Admin.ListExtensionsStatus? status = default,
            global::Qoder.Admin.ListExtensionsScope? scope = default,
            global::System.Collections.Generic.IList<global::Qoder.Admin.ListExtensionsContain>? contains = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询内容列表<br/>
        /// 分页查询企业内容（Plugin、Skill、Connector）。<br/>
        /// - 最后一页明确返回 `nextToken: ""`；空列表返回 `[]`。<br/>
        /// - 下一页须沿用相同筛选参数和页大小，仅替换 `nextToken`。
        /// </summary>
        /// <param name="collectionId"></param>
        /// <param name="keyword"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <param name="scope"></param>
        /// <param name="contains"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListExtensionsResponse>> ListExtensionsAsResponseAsync(
            string organizationId,
            string? collectionId = default,
            string? keyword = default,
            global::Qoder.Admin.ListExtensionsType? type = default,
            global::Qoder.Admin.ListExtensionsStatus? status = default,
            global::Qoder.Admin.ListExtensionsScope? scope = default,
            global::System.Collections.Generic.IList<global::Qoder.Admin.ListExtensionsContain>? contains = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}