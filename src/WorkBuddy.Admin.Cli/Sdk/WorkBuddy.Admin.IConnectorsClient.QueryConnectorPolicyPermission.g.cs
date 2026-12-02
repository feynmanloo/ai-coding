#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询成员最终生效的连接器权限<br/>
        /// 返回该成员命中的策略与最终结论（`hasAllow` / `allowKeys` / `denyKeys`）。<br/>
        /// 黑名单优先：同一连接器同时命中白名单与黑名单时，出现在 `denyKeys` 且不再出现在 `allowKeys`。<br/>
        /// `userId` 与 `oneidAliasId` 二选一。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>> QueryConnectorPolicyPermissionAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryConnectorPolicyPermissionRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员最终生效的连接器权限<br/>
        /// 返回该成员命中的策略与最终结论（`hasAllow` / `allowKeys` / `denyKeys`）。<br/>
        /// 黑名单优先：同一连接器同时命中白名单与黑名单时，出现在 `denyKeys` 且不再出现在 `allowKeys`。<br/>
        /// `userId` 与 `oneidAliasId` 二选一。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>>> QueryConnectorPolicyPermissionAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryConnectorPolicyPermissionRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员最终生效的连接器权限<br/>
        /// 返回该成员命中的策略与最终结论（`hasAllow` / `allowKeys` / `denyKeys`）。<br/>
        /// 黑名单优先：同一连接器同时命中白名单与黑名单时，出现在 `denyKeys` 且不再出现在 `allowKeys`。<br/>
        /// `userId` 与 `oneidAliasId` 二选一。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="userId"></param>
        /// <param name="oneidAliasId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponse2>> QueryConnectorPolicyPermissionAsync(
            string enterpriseId,
            string? userId = default,
            string? oneidAliasId = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}