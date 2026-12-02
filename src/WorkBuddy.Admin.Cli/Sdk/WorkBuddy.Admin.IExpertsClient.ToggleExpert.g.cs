#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IExpertsClient
    {
        /// <summary>
        /// 启用 / 禁用专家（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 内置与自建均可启停。禁用时 disabledReason 必填。source 必填（区分内置/自建）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> ToggleExpertAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.ToggleExpertSource source,

            global::WorkBuddy.Admin.ToggleExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 启用 / 禁用专家（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 内置与自建均可启停。禁用时 disabledReason 必填。source 必填（区分内置/自建）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.CommonResponse>> ToggleExpertAsResponseAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.ToggleExpertSource source,

            global::WorkBuddy.Admin.ToggleExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 启用 / 禁用专家（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 内置与自建均可启停。禁用时 disabledReason 必填。source 必填（区分内置/自建）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="enabled">
        /// true=启用，false=禁用<br/>
        /// Example: false
        /// </param>
        /// <param name="disabledReason">
        /// 禁用时必填<br/>
        /// Example: 下线整改
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> ToggleExpertAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.ToggleExpertSource source,
            bool enabled,
            string? disabledReason = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}