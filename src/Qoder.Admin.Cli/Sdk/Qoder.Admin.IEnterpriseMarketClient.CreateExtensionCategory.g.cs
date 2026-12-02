#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 创建分类<br/>
        /// 创建企业分类。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCategoryEnvelope> CreateExtensionCategoryAsync(
            string organizationId,

            global::Qoder.Admin.CreateExtensionCategoryRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建分类<br/>
        /// 创建企业分类。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionCategoryEnvelope>> CreateExtensionCategoryAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateExtensionCategoryRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建分类<br/>
        /// 创建企业分类。名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="name">
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="sortOrder">
        /// 排序值（int32）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCategoryEnvelope> CreateExtensionCategoryAsync(
            string organizationId,
            string name,
            int? sortOrder = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}