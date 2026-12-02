#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMetricsClient
    {
        /// <summary>
        /// 活跃状态分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业用户的活跃状态分析数据，包括活跃用户数、活跃率、活跃用户分布等指标
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>> QueryDashboardActivityAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryDashboardActivityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 活跃状态分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业用户的活跃状态分析数据，包括活跃用户数、活跃率、活跃用户分布等指标
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>>> QueryDashboardActivityAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryDashboardActivityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 活跃状态分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业用户的活跃状态分析数据，包括活跃用户数、活跃率、活跃用户分布等指标
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="timeRange">
        /// 时间范围筛选
        /// </param>
        /// <param name="memberFilter">
        /// 成员筛选
        /// </param>
        /// <param name="clientFilter">
        /// 客户端筛选
        /// </param>
        /// <param name="pluginFilter">
        /// 插件版本筛选
        /// </param>
        /// <param name="viewType">
        /// 视图类型<br/>
        /// Example: metrics
        /// </param>
        /// <param name="activityOptions">
        /// 活跃状态分析特有选项
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardActivityResponse2>> QueryDashboardActivityAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryDashboardActivityRequestTimeRange timeRange,
            global::WorkBuddy.Admin.MemberFilter memberFilter,
            global::WorkBuddy.Admin.ClientFilter clientFilter,
            global::WorkBuddy.Admin.PluginFilter pluginFilter,
            global::WorkBuddy.Admin.QueryDashboardActivityRequestViewType viewType,
            global::WorkBuddy.Admin.QueryDashboardActivityRequestActivityOptions activityOptions,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}