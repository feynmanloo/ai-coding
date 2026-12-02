#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 归档服务账号<br/>
        /// 归档服务账号，无需请求体。使用组织 API Key 认证。归档后：<br/>
        /// - 服务账号状态变为 `archived`，`activeKeyCount` 为 `0`，`tokenValidAfter` 为归档时间；<br/>
        /// - 该账号所有未吊销的长期 Key 被级联吊销；<br/>
        /// - 不能再创建或轮转长期 Key（返回 `400 ServiceAccountArchived`）；<br/>
        /// - 历史用量仍可通过用量 API 查询；<br/>
        /// - 不提供取消归档接口。<br/>
        /// 重复归档同一账号不会重复改变状态。已签发的短期 Token 可能在网关凭证状态缓存刷新前继续被接受。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccount> ArchiveServiceAccountAsync(
            string organizationId,
            string serviceAccountId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 归档服务账号<br/>
        /// 归档服务账号，无需请求体。使用组织 API Key 认证。归档后：<br/>
        /// - 服务账号状态变为 `archived`，`activeKeyCount` 为 `0`，`tokenValidAfter` 为归档时间；<br/>
        /// - 该账号所有未吊销的长期 Key 被级联吊销；<br/>
        /// - 不能再创建或轮转长期 Key（返回 `400 ServiceAccountArchived`）；<br/>
        /// - 历史用量仍可通过用量 API 查询；<br/>
        /// - 不提供取消归档接口。<br/>
        /// 重复归档同一账号不会重复改变状态。已签发的短期 Token 可能在网关凭证状态缓存刷新前继续被接受。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ServiceAccount>> ArchiveServiceAccountAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}