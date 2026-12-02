#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 修改企业用户密码<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 本接口只修改 Keycloak 登录密码，**不因**席位/权限迁 OneID 关闭。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordResponse> UpdateEnterpriseUserPasswordAsync(
            string enterpriseId,
            string userId,

            global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改企业用户密码<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 本接口只修改 Keycloak 登录密码，**不因**席位/权限迁 OneID 关闭。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordResponse>> UpdateEnterpriseUserPasswordAsResponseAsync(
            string enterpriseId,
            string userId,

            global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改企业用户密码<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 本接口只修改 Keycloak 登录密码，**不因**席位/权限迁 OneID 关闭。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="password">
        /// 密码<br/>
        /// Example: Password123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.UpdateEnterpriseUserPasswordResponse> UpdateEnterpriseUserPasswordAsync(
            string enterpriseId,
            string userId,
            string? password = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}