#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 新建下发策略<br/>
        /// 语义对齐控制台：`allow` 白名单、`deny` 黑名单，同一成员同时命中时**黑名单优先**。<br/>
        /// 作用范围支持成员与部门；OneID 企业成员可用 `oneidAliasId` 指定（服务端换成 WB userID）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>> CreateConnectorPolicyAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateConnectorPolicyRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 新建下发策略<br/>
        /// 语义对齐控制台：`allow` 白名单、`deny` 黑名单，同一成员同时命中时**黑名单优先**。<br/>
        /// 作用范围支持成员与部门；OneID 企业成员可用 `oneidAliasId` 指定（服务端换成 WB userID）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>>> CreateConnectorPolicyAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateConnectorPolicyRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 新建下发策略<br/>
        /// 语义对齐控制台：`allow` 白名单、`deny` 黑名单，同一成员同时命中时**黑名单优先**。<br/>
        /// 作用范围支持成员与部门；OneID 企业成员可用 `oneidAliasId` 指定（服务端换成 WB userID）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="name"></param>
        /// <param name="policyType"></param>
        /// <param name="items"></param>
        /// <param name="scopes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorPolicyResponse2>> CreateConnectorPolicyAsync(
            string enterpriseId,
            string name,
            global::WorkBuddy.Admin.CreateConnectorPolicyRequestPolicyType policyType,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem> items,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope> scopes,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}