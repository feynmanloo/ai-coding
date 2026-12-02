#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 调整企业默认额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整企业的**默认成员额度**。该接口仅对**尚未单独配置过额度的成员**生效（即使用企业默认额度的成员）；<br/>
        /// 已通过「批量调整指定成员额度」或「调整部门下所有成员额度」等接口单独配置过额度的成员，<br/>
        /// 不会受本接口影响，需要通过对应的成员/部门额度调整接口单独调整。<br/>
        /// 设置为 limited 时必须提供 newLimit；设置为 unlimited 时可省略 newLimit。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> UpdateUsageDefaultQuotaAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 调整企业默认额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整企业的**默认成员额度**。该接口仅对**尚未单独配置过额度的成员**生效（即使用企业默认额度的成员）；<br/>
        /// 已通过「批量调整指定成员额度」或「调整部门下所有成员额度」等接口单独配置过额度的成员，<br/>
        /// 不会受本接口影响，需要通过对应的成员/部门额度调整接口单独调整。<br/>
        /// 设置为 limited 时必须提供 newLimit；设置为 unlimited 时可省略 newLimit。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.CommonResponse>> UpdateUsageDefaultQuotaAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 调整企业默认额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整企业的**默认成员额度**。该接口仅对**尚未单独配置过额度的成员**生效（即使用企业默认额度的成员）；<br/>
        /// 已通过「批量调整指定成员额度」或「调整部门下所有成员额度」等接口单独配置过额度的成员，<br/>
        /// 不会受本接口影响，需要通过对应的成员/部门额度调整接口单独调整。<br/>
        /// 设置为 limited 时必须提供 newLimit；设置为 unlimited 时可省略 newLimit。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="limitType">
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </param>
        /// <param name="newLimit">
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 2000
        /// </param>
        /// <param name="cycleType">
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> UpdateUsageDefaultQuotaAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType limitType,
            long? newLimit = default,
            string? cycleType = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}