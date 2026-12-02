#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 获取内容详情<br/>
        /// 获取单个企业内容详情（响应为内容对象本身，无外层包装）。Connector 会返回 `revision`，更新元信息或下发策略时作为 `expectedRevision` 传入。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtension> GetExtensionAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取内容详情<br/>
        /// 获取单个企业内容详情（响应为内容对象本身，无外层包装）。Connector 会返回 `revision`，更新元信息或下发策略时作为 `expectedRevision` 传入。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtension>> GetExtensionAsResponseAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}