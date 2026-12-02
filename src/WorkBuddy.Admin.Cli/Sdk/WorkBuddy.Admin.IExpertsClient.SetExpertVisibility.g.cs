#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IExpertsClient
    {
        /// <summary>
        /// 设置专家可见范围（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// type=all 全员可见；type=scope_list 按 scopes 指定。配置后实时生效。source 必填（区分内置/自建）。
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> SetExpertVisibilityAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.SetExpertVisibilitySource source,

            global::WorkBuddy.Admin.SetExpertVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置专家可见范围（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// type=all 全员可见；type=scope_list 按 scopes 指定。配置后实时生效。source 必填（区分内置/自建）。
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.CommonResponse>> SetExpertVisibilityAsResponseAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.SetExpertVisibilitySource source,

            global::WorkBuddy.Admin.SetExpertVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置专家可见范围（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// type=all 全员可见；type=scope_list 按 scopes 指定。配置后实时生效。source 必填（区分内置/自建）。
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
        /// <param name="type">
        /// Example: scope_list
        /// </param>
        /// <param name="scopes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> SetExpertVisibilityAsync(
            string enterpriseId,
            string expertRef,
            global::WorkBuddy.Admin.SetExpertVisibilitySource source,
            global::WorkBuddy.Admin.SetExpertVisibilityRequestType type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.SetExpertVisibilityRequestScope>? scopes = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}