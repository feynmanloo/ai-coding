#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 轮转长期 Key<br/>
        /// 轮转长期 Key，无需请求体。使用组织 API Key 认证。轮转时：<br/>
        /// - 创建一个继承原 Key 名称、Scope 和过期时间的新 Key；<br/>
        /// - 吊销原 Key；<br/>
        /// - 返回新 Key 的一次性明文 `token`。<br/>
        /// 已吊销或已过期的 Key 不能轮转；已归档服务账号不能轮转 Key（`400 ServiceAccountArchived`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="keyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccountKeyWithToken> RotateServiceAccountKeyAsync(
            string organizationId,
            string serviceAccountId,
            string keyId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 轮转长期 Key<br/>
        /// 轮转长期 Key，无需请求体。使用组织 API Key 认证。轮转时：<br/>
        /// - 创建一个继承原 Key 名称、Scope 和过期时间的新 Key；<br/>
        /// - 吊销原 Key；<br/>
        /// - 返回新 Key 的一次性明文 `token`。<br/>
        /// 已吊销或已过期的 Key 不能轮转；已归档服务账号不能轮转 Key（`400 ServiceAccountArchived`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="keyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ServiceAccountKeyWithToken>> RotateServiceAccountKeyAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            string keyId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}