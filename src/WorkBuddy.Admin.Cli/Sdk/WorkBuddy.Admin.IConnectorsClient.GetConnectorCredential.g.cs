#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询认证配置<br/>
        /// 仅支持自建连接器。敏感值一律脱敏返回（`clientSecret` / `apiKey` / `bearerToken`<br/>
        /// 固定回显 `********`），不提供任何明文导出能力。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorCredentialResponse2>> GetConnectorCredentialAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询认证配置<br/>
        /// 仅支持自建连接器。敏感值一律脱敏返回（`clientSecret` / `apiKey` / `bearerToken`<br/>
        /// 固定回显 `********`），不提供任何明文导出能力。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorCredentialResponse2>>> GetConnectorCredentialAsResponseAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}