#nullable enable

namespace Trae.Admin
{
    public partial interface IAuthClient
    {
        /// <summary>
        /// 获取访问令牌<br/>
        /// 使用应用凭据（`app_id`、`app_secret`）获取访问令牌 `access_token`。所有业务接口均使用 Bearer Token 鉴权，<br/>
        /// 需在请求头中携带 `Authorization: Bearer {access_token}`。<br/>
        /// 应用凭据在 TRAE 企业版控制台「企业配置 &gt; 开放平台 &gt; 应用凭据」中创建，`app_secret` 仅在创建时显示一次。<br/>
        /// - 访问令牌默认有效期 7200 秒（2 小时）。令牌过期时业务接口返回错误码 `1002`，需重新调用本接口获取新令牌。<br/>
        /// - 最佳实践：剩余有效期小于 30 分钟时即可重新获取；建议在过期前 5 分钟主动刷新。<br/>
        /// - 本接口无需携带访问令牌。凭据错误时返回错误码 `1001`（鉴权失败，或 App Key 不存在）。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.CreateAccessTokenResponse> CreateAccessTokenAsync(

            global::Trae.Admin.CreateAccessTokenRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取访问令牌<br/>
        /// 使用应用凭据（`app_id`、`app_secret`）获取访问令牌 `access_token`。所有业务接口均使用 Bearer Token 鉴权，<br/>
        /// 需在请求头中携带 `Authorization: Bearer {access_token}`。<br/>
        /// 应用凭据在 TRAE 企业版控制台「企业配置 &gt; 开放平台 &gt; 应用凭据」中创建，`app_secret` 仅在创建时显示一次。<br/>
        /// - 访问令牌默认有效期 7200 秒（2 小时）。令牌过期时业务接口返回错误码 `1002`，需重新调用本接口获取新令牌。<br/>
        /// - 最佳实践：剩余有效期小于 30 分钟时即可重新获取；建议在过期前 5 分钟主动刷新。<br/>
        /// - 本接口无需携带访问令牌。凭据错误时返回错误码 `1001`（鉴权失败，或 App Key 不存在）。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.CreateAccessTokenResponse>> CreateAccessTokenAsResponseAsync(

            global::Trae.Admin.CreateAccessTokenRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取访问令牌<br/>
        /// 使用应用凭据（`app_id`、`app_secret`）获取访问令牌 `access_token`。所有业务接口均使用 Bearer Token 鉴权，<br/>
        /// 需在请求头中携带 `Authorization: Bearer {access_token}`。<br/>
        /// 应用凭据在 TRAE 企业版控制台「企业配置 &gt; 开放平台 &gt; 应用凭据」中创建，`app_secret` 仅在创建时显示一次。<br/>
        /// - 访问令牌默认有效期 7200 秒（2 小时）。令牌过期时业务接口返回错误码 `1002`，需重新调用本接口获取新令牌。<br/>
        /// - 最佳实践：剩余有效期小于 30 分钟时即可重新获取；建议在过期前 5 分钟主动刷新。<br/>
        /// - 本接口无需携带访问令牌。凭据错误时返回错误码 `1001`（鉴权失败，或 App Key 不存在）。
        /// </summary>
        /// <param name="appId">
        /// 应用唯一标识，在控制台创建应用凭据后获取。
        /// </param>
        /// <param name="appSecret">
        /// 应用密钥，在控制台创建应用凭据后获取（仅显示一次）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.CreateAccessTokenResponse> CreateAccessTokenAsync(
            string appId,
            string appSecret,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}