#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询企业额度控制周期<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 查询企业统一额度控制周期类型、当前周期起止时间和下一周期起始时间。<br/>
        /// 周期起止与企业管理后台「计量设置」保持一致，由 `cycleMode` 决定切分口径：<br/>
        /// | cycleMode | 含义 | 示例周期 |<br/>
        /// |---|---|---|<br/>
        /// | `default` | 按订阅生效日切片（跟随企业订阅开通日） | 2026-08-12 ~ 2026-09-11 |<br/>
        /// | `natural_month` | 自然月切片 | 2026-09-01 ~ 2026-09-30 |<br/>
        /// 注意：`cycleType` 是限量档位标签（MONTHLY 等），**不决定周期怎么切分**，请以 `cycleMode` 为准。<br/>
        /// 时间均为北京时间（+08:00），精确到秒，与企业管理后台展示的周期起止一致：<br/>
        /// `cycleStart` 为周期第一秒（含），`cycleEnd` 为周期最后一秒（含，如 `23:59:59`），<br/>
        /// `nextCycleStart` 为下一周期第一秒（= `cycleEnd` + 1 秒，即额度重置时刻）。<br/>
        /// 判断某时刻 `t` 是否落在当前周期内，推荐使用 `cycleStart &lt;= t &lt; nextCycleStart`。<br/>
        /// 企业无有效固定包（未购买订阅）时，三个时间字段返回空串。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2>> GetUsageQuotaCycleAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询企业额度控制周期<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 查询企业统一额度控制周期类型、当前周期起止时间和下一周期起始时间。<br/>
        /// 周期起止与企业管理后台「计量设置」保持一致，由 `cycleMode` 决定切分口径：<br/>
        /// | cycleMode | 含义 | 示例周期 |<br/>
        /// |---|---|---|<br/>
        /// | `default` | 按订阅生效日切片（跟随企业订阅开通日） | 2026-08-12 ~ 2026-09-11 |<br/>
        /// | `natural_month` | 自然月切片 | 2026-09-01 ~ 2026-09-30 |<br/>
        /// 注意：`cycleType` 是限量档位标签（MONTHLY 等），**不决定周期怎么切分**，请以 `cycleMode` 为准。<br/>
        /// 时间均为北京时间（+08:00），精确到秒，与企业管理后台展示的周期起止一致：<br/>
        /// `cycleStart` 为周期第一秒（含），`cycleEnd` 为周期最后一秒（含，如 `23:59:59`），<br/>
        /// `nextCycleStart` 为下一周期第一秒（= `cycleEnd` + 1 秒，即额度重置时刻）。<br/>
        /// 判断某时刻 `t` 是否落在当前周期内，推荐使用 `cycleStart &lt;= t &lt; nextCycleStart`。<br/>
        /// 企业无有效固定包（未购买订阅）时，三个时间字段返回空串。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetUsageQuotaCycleResponse2>>> GetUsageQuotaCycleAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}