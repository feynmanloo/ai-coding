#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 删除内容<br/>
        /// 移除企业内容并执行相关企业包清理，不承诺可恢复。不会删除公共市场的源作品。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteExtensionAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除内容<br/>
        /// 移除企业内容并执行相关企业包清理，不承诺可恢复。不会删除公共市场的源作品。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse> DeleteExtensionAsResponseAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}