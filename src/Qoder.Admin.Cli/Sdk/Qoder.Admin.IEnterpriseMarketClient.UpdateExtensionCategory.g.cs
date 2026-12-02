#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 更新分类<br/>
        /// 至少提供一个字段。系统分类 uncategorized 不可修改。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCategoryEnvelope> UpdateExtensionCategoryAsync(
            string organizationId,
            string categoryId,

            global::Qoder.Admin.UpdateExtensionCategoryRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新分类<br/>
        /// 至少提供一个字段。系统分类 uncategorized 不可修改。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionCategoryEnvelope>> UpdateExtensionCategoryAsResponseAsync(
            string organizationId,
            string categoryId,

            global::Qoder.Admin.UpdateExtensionCategoryRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新分类<br/>
        /// 至少提供一个字段。系统分类 uncategorized 不可修改。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="name">
        /// 非空分类名称，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="sortOrder">
        /// 排序值（int32）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCategoryEnvelope> UpdateExtensionCategoryAsync(
            string organizationId,
            string categoryId,
            string? name = default,
            int? sortOrder = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}