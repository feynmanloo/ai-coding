#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 删除分类<br/>
        /// 仍被内容引用时返回 409；先调整内容分类再删除。系统分类 uncategorized 不可删除。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteExtensionCategoryAsync(
            string organizationId,
            string categoryId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除分类<br/>
        /// 仍被内容引用时返回 409；先调整内容分类再删除。系统分类 uncategorized 不可删除。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="categoryId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse> DeleteExtensionCategoryAsResponseAsync(
            string organizationId,
            string categoryId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}