#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询下发策略列表<br/>
        /// 支持按名称模糊搜索与策略类型筛选。`policyType`：`allow` = 白名单，`deny` = 黑名单。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="keyword"></param>
        /// <param name="policyType"></param>
        /// <param name="pageNum">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorPoliciesResponse2>> ListConnectorPoliciesAsync(
            string enterpriseId,
            string? keyword = default,
            global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType? policyType = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询下发策略列表<br/>
        /// 支持按名称模糊搜索与策略类型筛选。`policyType`：`allow` = 白名单，`deny` = 黑名单。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="keyword"></param>
        /// <param name="policyType"></param>
        /// <param name="pageNum">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorPoliciesResponse2>>> ListConnectorPoliciesAsResponseAsync(
            string enterpriseId,
            string? keyword = default,
            global::WorkBuddy.Admin.ListConnectorPoliciesPolicyType? policyType = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}