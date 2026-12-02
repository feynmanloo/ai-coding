#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询企业默认额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 查询企业的默认成员额度配置（周期类型及限量值）。cycleLimit 为 -1 时表示不限量。<br/>
        /// 响应还会附带当前周期字段（cycleMode / cycleStart / cycleEnd / nextCycleStart），语义与<br/>
        /// 「查询企业额度控制周期」接口一致。这些字段为兼容保留，周期信息不可用时会整体省略；<br/>
        /// 只需要周期信息时请直接调用 `GET /openapi/usage/quota-cycle`。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2>> GetUsageDefaultQuotaAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询企业默认额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 查询企业的默认成员额度配置（周期类型及限量值）。cycleLimit 为 -1 时表示不限量。<br/>
        /// 响应还会附带当前周期字段（cycleMode / cycleStart / cycleEnd / nextCycleStart），语义与<br/>
        /// 「查询企业额度控制周期」接口一致。这些字段为兼容保留，周期信息不可用时会整体省略；<br/>
        /// 只需要周期信息时请直接调用 `GET /openapi/usage/quota-cycle`。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageDefaultQuotaResponse2>>> GetUsageDefaultQuotaAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}