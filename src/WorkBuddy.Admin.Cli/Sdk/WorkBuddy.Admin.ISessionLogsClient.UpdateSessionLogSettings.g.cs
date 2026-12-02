#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISessionLogsClient
    {
        /// <summary>
        /// 更新对话日志设置<br/>
        /// &gt; **说明**：本接口后期将会下线，可观测域无对应的设置接口，<br/>
        /// &gt; 会话追踪由企业超管在管理后台「可观测中心」确认开启。迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 开启或关闭对话日志记录，并可同时调整保留天数。<br/>
        /// - `enabled` 为必填。传 `false` 即关闭采集；<br/>
        /// - `retentionDays` 选填，**省略时保留原有取值**；取值范围 `1 ~ maxRetentionDays`（可由「查询对话日志设置」获取上限），超出返回 400；<br/>
        /// - 从关闭切换为开启时，服务端会刷新「开启采集时间」。由于读接口的时间范围会被收窄到该时间之后，<br/>
        ///   **重新开启后，上一轮采集的历史数据将不再可见**。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> UpdateSessionLogSettingsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateSessionLogSettingsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新对话日志设置<br/>
        /// &gt; **说明**：本接口后期将会下线，可观测域无对应的设置接口，<br/>
        /// &gt; 会话追踪由企业超管在管理后台「可观测中心」确认开启。迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 开启或关闭对话日志记录，并可同时调整保留天数。<br/>
        /// - `enabled` 为必填。传 `false` 即关闭采集；<br/>
        /// - `retentionDays` 选填，**省略时保留原有取值**；取值范围 `1 ~ maxRetentionDays`（可由「查询对话日志设置」获取上限），超出返回 400；<br/>
        /// - 从关闭切换为开启时，服务端会刷新「开启采集时间」。由于读接口的时间范围会被收窄到该时间之后，<br/>
        ///   **重新开启后，上一轮采集的历史数据将不再可见**。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.CommonResponse>> UpdateSessionLogSettingsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateSessionLogSettingsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新对话日志设置<br/>
        /// &gt; **说明**：本接口后期将会下线，可观测域无对应的设置接口，<br/>
        /// &gt; 会话追踪由企业超管在管理后台「可观测中心」确认开启。迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 开启或关闭对话日志记录，并可同时调整保留天数。<br/>
        /// - `enabled` 为必填。传 `false` 即关闭采集；<br/>
        /// - `retentionDays` 选填，**省略时保留原有取值**；取值范围 `1 ~ maxRetentionDays`（可由「查询对话日志设置」获取上限），超出返回 400；<br/>
        /// - 从关闭切换为开启时，服务端会刷新「开启采集时间」。由于读接口的时间范围会被收窄到该时间之后，<br/>
        ///   **重新开启后，上一轮采集的历史数据将不再可见**。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="enabled">
        /// 是否开启对话日志采集（必填）<br/>
        /// Example: true
        /// </param>
        /// <param name="retentionDays">
        /// 保留天数，省略则保留原有取值；上限见「查询对话日志设置」的 maxRetentionDays<br/>
        /// Example: 7
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> UpdateSessionLogSettingsAsync(
            string enterpriseId,
            bool enabled,
            int? retentionDays = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}