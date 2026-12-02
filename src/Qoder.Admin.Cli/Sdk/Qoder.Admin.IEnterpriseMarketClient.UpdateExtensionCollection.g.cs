#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 更新集合<br/>
        /// 至少提供一个字段；省略的字段保持原值。不能修改 `type` 或 `products`。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCollectionEnvelope> UpdateExtensionCollectionAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.UpdateExtensionCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新集合<br/>
        /// 至少提供一个字段；省略的字段保持原值。不能修改 `type` 或 `products`。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionCollectionEnvelope>> UpdateExtensionCollectionAsResponseAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.UpdateExtensionCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新集合<br/>
        /// 至少提供一个字段；省略的字段保持原值。不能修改 `type` 或 `products`。<br/>
        /// 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="name">
        /// 非空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="displayName">
        /// 最多 256 个 UTF-8 字节。
        /// </param>
        /// <param name="description">
        /// 最多 2048 个 UTF-8 字节。
        /// </param>
        /// <param name="visibility">
        /// 集合的市场可见范围。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCollectionEnvelope> UpdateExtensionCollectionAsync(
            string organizationId,
            string collectionId,
            string? name = default,
            string? displayName = default,
            string? description = default,
            global::Qoder.Admin.MarketVisibility? visibility = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}