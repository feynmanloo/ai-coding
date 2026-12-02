#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 获取分类详情<br/>
        /// 获取单个分类详情（响应为分类对象本身，无外层包装）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionCategory> GetExtensionCategoryAsync(
            string organizationId,
            string categoryId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取分类详情<br/>
        /// 获取单个分类详情（响应为分类对象本身，无外层包装）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionCategory>> GetExtensionCategoryAsResponseAsync(
            string organizationId,
            string categoryId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}