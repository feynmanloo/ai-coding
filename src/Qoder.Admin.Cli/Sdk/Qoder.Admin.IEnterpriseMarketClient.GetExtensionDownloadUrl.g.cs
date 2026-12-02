#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 获取内容下载地址<br/>
        /// 返回包含短期下载 URL 的 JSON（非重定向）。仅 Plugin 和 Skill 支持；Skill 返回原始 Skill ZIP。<br/>
        /// 下载地址短期有效，响应包含 `Cache-Control: no-store`，请勿缓存或公开转发。下载依赖失败返回 503（DEPENDENCY_UNAVAILABLE）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionDownload> GetExtensionDownloadUrlAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取内容下载地址<br/>
        /// 返回包含短期下载 URL 的 JSON（非重定向）。仅 Plugin 和 Skill 支持；Skill 返回原始 Skill ZIP。<br/>
        /// 下载地址短期有效，响应包含 `Cache-Control: no-store`，请勿缓存或公开转发。下载依赖失败返回 503（DEPENDENCY_UNAVAILABLE）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionDownload>> GetExtensionDownloadUrlAsResponseAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}