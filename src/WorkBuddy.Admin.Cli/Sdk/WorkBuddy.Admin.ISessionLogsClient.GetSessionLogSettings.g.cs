#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISessionLogsClient
    {
        /// <summary>
        /// 查询对话日志设置<br/>
        /// &gt; **说明**：本接口后期将会下线，可观测域无对应的设置接口，<br/>
        /// &gt; 会话追踪由企业超管在管理后台「可观测中心」确认开启。迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 查询企业当前的对话日志采集状态、开启时间与保留天数。<br/>
        /// 本接口**不要求**采集已开启 —— 采集关闭时同样正常返回（`enabled: false`），<br/>
        /// 以便调用方获知当前状态。企业从未配置过时返回未开启的默认值。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogSettingsResponse2>> GetSessionLogSettingsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话日志设置<br/>
        /// &gt; **说明**：本接口后期将会下线，可观测域无对应的设置接口，<br/>
        /// &gt; 会话追踪由企业超管在管理后台「可观测中心」确认开启。迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 查询企业当前的对话日志采集状态、开启时间与保留天数。<br/>
        /// 本接口**不要求**采集已开启 —— 采集关闭时同样正常返回（`enabled: false`），<br/>
        /// 以便调用方获知当前状态。企业从未配置过时返回未开启的默认值。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogSettingsResponse2>>> GetSessionLogSettingsAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}