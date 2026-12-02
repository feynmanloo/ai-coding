#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 吊销长期 Key<br/>
        /// 吊销长期 Key。使用组织 API Key 认证。<br/>
        /// - 重复吊销同一个 Key 仍返回成功。<br/>
        /// - 已吊销 Key 不能再用于认证或轮转。<br/>
        /// - 已签发的短期 Token 可能在网关凭证状态缓存刷新前继续被接受。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="keyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task RevokeServiceAccountKeyAsync(
            string organizationId,
            string serviceAccountId,
            string keyId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 吊销长期 Key<br/>
        /// 吊销长期 Key。使用组织 API Key 认证。<br/>
        /// - 重复吊销同一个 Key 仍返回成功。<br/>
        /// - 已吊销 Key 不能再用于认证或轮转。<br/>
        /// - 已签发的短期 Token 可能在网关凭证状态缓存刷新前继续被接受。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="keyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse> RevokeServiceAccountKeyAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            string keyId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}