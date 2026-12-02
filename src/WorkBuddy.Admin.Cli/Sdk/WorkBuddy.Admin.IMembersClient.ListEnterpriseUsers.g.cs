#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 查询企业成员列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 查询企业成员列表，支持按部门、关键字、插件状态过滤。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="page">
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 10<br/>
        /// Example: 20
        /// </param>
        /// <param name="keyword">
        /// Example: zhangsan
        /// </param>
        /// <param name="dep">
        /// Example: dept_001
        /// </param>
        /// <param name="includeSubtree">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="isRoot">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="pluginEnabled">
        /// Example: 1
        /// </param>
        /// <param name="useCache">
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="exactMatch">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.ListEnterpriseUsersResponse> ListEnterpriseUsersAsync(
            string enterpriseId,
            int? page = default,
            int? pageSize = default,
            string? keyword = default,
            string? dep = default,
            bool? includeSubtree = default,
            bool? isRoot = default,
            int? pluginEnabled = default,
            bool? useCache = default,
            bool? exactMatch = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询企业成员列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 查询企业成员列表，支持按部门、关键字、插件状态过滤。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="page">
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 10<br/>
        /// Example: 20
        /// </param>
        /// <param name="keyword">
        /// Example: zhangsan
        /// </param>
        /// <param name="dep">
        /// Example: dept_001
        /// </param>
        /// <param name="includeSubtree">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="isRoot">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="pluginEnabled">
        /// Example: 1
        /// </param>
        /// <param name="useCache">
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="exactMatch">
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.ListEnterpriseUsersResponse>> ListEnterpriseUsersAsResponseAsync(
            string enterpriseId,
            int? page = default,
            int? pageSize = default,
            string? keyword = default,
            string? dep = default,
            bool? includeSubtree = default,
            bool? isRoot = default,
            int? pluginEnabled = default,
            bool? useCache = default,
            bool? exactMatch = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}