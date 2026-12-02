#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 设置连接器可见范围<br/>
        /// 内置与自建连接器均支持。`visibilityType=scope_list` 时必须传 `scopes`（成员 / 部门），<br/>
        /// 与后台控制台设置效果一致。写成功后立即失效连接器缓存。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>> SetConnectorVisibilityAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.SetConnectorVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置连接器可见范围<br/>
        /// 内置与自建连接器均支持。`visibilityType=scope_list` 时必须传 `scopes`（成员 / 部门），<br/>
        /// 与后台控制台设置效果一致。写成功后立即失效连接器缓存。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>>> SetConnectorVisibilityAsResponseAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.SetConnectorVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置连接器可见范围<br/>
        /// 内置与自建连接器均支持。`visibilityType=scope_list` 时必须传 `scopes`（成员 / 部门），<br/>
        /// 与后台控制台设置效果一致。写成功后立即失效连接器缓存。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="visibilityType"></param>
        /// <param name="scopes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.SetConnectorVisibilityResponse2>> SetConnectorVisibilityAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType visibilityType,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>? scopes = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}