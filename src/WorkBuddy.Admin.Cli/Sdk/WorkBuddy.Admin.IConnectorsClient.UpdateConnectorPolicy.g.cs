#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 更新下发策略<br/>
        /// `items` / `scopes` 传空数组表示清空；不传表示保持不变。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="policyId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>> UpdateConnectorPolicyAsync(
            string enterpriseId,
            long policyId,

            global::WorkBuddy.Admin.UpdateConnectorPolicyRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新下发策略<br/>
        /// `items` / `scopes` 传空数组表示清空；不传表示保持不变。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="policyId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>>> UpdateConnectorPolicyAsResponseAsync(
            string enterpriseId,
            long policyId,

            global::WorkBuddy.Admin.UpdateConnectorPolicyRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新下发策略<br/>
        /// `items` / `scopes` 传空数组表示清空；不传表示保持不变。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="policyId"></param>
        /// <param name="name"></param>
        /// <param name="policyType"></param>
        /// <param name="items"></param>
        /// <param name="scopes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorPolicyResponse2>> UpdateConnectorPolicyAsync(
            string enterpriseId,
            long policyId,
            string? name = default,
            global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType? policyType = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem>? items = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope>? scopes = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}