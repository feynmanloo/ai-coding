#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询 OAuth 回调地址<br/>
        /// 查询自建 OAuth2 连接器（`authType=oauth2_code`）的回调地址，用于回填到三方平台的 OAuth 回调白名单。<br/>
        /// 返回的是授权流程实际下发给三方的 `redirect_uri`：连接器显式配置了回调地址则返回配置值<br/>
        /// （`source=configured`），否则按调用方访问的域名现拼（`source=derived`）。<br/>
        /// 内置连接器、非 OAuth2 认证类型的连接器返回 400。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2>> GetConnectorOauthRedirectUrlAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询 OAuth 回调地址<br/>
        /// 查询自建 OAuth2 连接器（`authType=oauth2_code`）的回调地址，用于回填到三方平台的 OAuth 回调白名单。<br/>
        /// 返回的是授权流程实际下发给三方的 `redirect_uri`：连接器显式配置了回调地址则返回配置值<br/>
        /// （`source=configured`），否则按调用方访问的域名现拼（`source=derived`）。<br/>
        /// 内置连接器、非 OAuth2 认证类型的连接器返回 400。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponse2>>> GetConnectorOauthRedirectUrlAsResponseAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}