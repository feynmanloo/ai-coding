#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMetricsClient
    {
        /// <summary>
        /// 对话分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业的对话使用分析数据，包括对话次数、对话用户数、对话类型分布、能力使用情况等
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>> QueryDashboardDialogAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryDashboardDialogRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 对话分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业的对话使用分析数据，包括对话次数、对话用户数、对话类型分布、能力使用情况等
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>>> QueryDashboardDialogAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryDashboardDialogRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 对话分析<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 获取企业的对话使用分析数据，包括对话次数、对话用户数、对话类型分布、能力使用情况等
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
        /// <param name="dialogOptions">
        /// 对话分析特有选项
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryDashboardDialogResponse2>> QueryDashboardDialogAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.TimeRange timeRange,
            global::WorkBuddy.Admin.MemberFilter memberFilter,
            global::WorkBuddy.Admin.ClientFilter clientFilter,
            global::WorkBuddy.Admin.PluginFilter pluginFilter,
            global::WorkBuddy.Admin.QueryDashboardDialogRequestViewType viewType,
            global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptions? dialogOptions = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}