#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 创建集合<br/>
        /// 创建企业集合。`type` 与 `products` 创建后不可修改。集合的 `visibility` 决定成员是否能在市场看到集合。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCollectionEnvelope> CreateExtensionCollectionAsync(
            string organizationId,

            global::Qoder.Admin.CreateExtensionCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建集合<br/>
        /// 创建企业集合。`type` 与 `products` 创建后不可修改。集合的 `visibility` 决定成员是否能在市场看到集合。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionCollectionEnvelope>> CreateExtensionCollectionAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateExtensionCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建集合<br/>
        /// 创建企业集合。`type` 与 `products` 创建后不可修改。集合的 `visibility` 决定成员是否能在市场看到集合。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="name">
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="displayName">
        /// 显示名称，最多 256 个 UTF-8 字节。
        /// </param>
        /// <param name="description">
        /// 描述，最多 2048 个 UTF-8 字节。
        /// </param>
        /// <param name="type">
        /// 集合类型；创建后不可修改。
        /// </param>
        /// <param name="products">
        /// 适用产品，传 ["qoder"]；创建后不能通过本接口修改。
        /// </param>
        /// <param name="visibility">
        /// 集合的市场可见范围。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCollectionEnvelope> CreateExtensionCollectionAsync(
            string organizationId,
            string name,
            global::Qoder.Admin.CreateExtensionCollectionRequestType type,
            global::System.Collections.Generic.IList<string> products,
            global::Qoder.Admin.MarketVisibility visibility,
            string? displayName = default,
            string? description = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}