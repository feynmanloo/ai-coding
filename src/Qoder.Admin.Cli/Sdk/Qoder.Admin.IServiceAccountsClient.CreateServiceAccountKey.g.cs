#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 创建长期 Key<br/>
        /// 为服务账号创建长期 Service Account Key。使用组织 API Key 认证。<br/>
        /// - 明文 `token` 只在创建或轮转成功响应中返回一次；查询列表只返回脱敏的 `tokenDisplay`，无法恢复明文 Token。<br/>
        /// - 长期 Key 应立即保存到服务端密钥系统，避免写入日志、URL、错误消息或源码。<br/>
        /// - 可用 Scope 请与 Qoder 实施团队确认（不支持的 Scope 返回 `400 ServiceAccountKeyScopeUnsupported`）；单个 Key 的 Scope 不得为空或重复，最多 20 个，每个最长 100 个字符。<br/>
        /// - 单个服务账号默认最多拥有 5 个有效且未过期的 Key（超出返回 `400 ServiceAccountKeyLimitExceeded`）；同一组织默认最多拥有 100 个有效服务账号、500 个有效且未过期的 Key（超出返回 `400 OrganizationServiceAccountKeyLimitExceeded`），实际限额以组织配置为准；已吊销或已过期的 Key 不计入上限。<br/>
        /// - 已归档服务账号不能创建 Key（`400 ServiceAccountArchived`）；Key 唯一性冲突返回 `409 ServiceAccountKeyAlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccountKeyWithToken> CreateServiceAccountKeyAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.CreateServiceAccountKeyRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建长期 Key<br/>
        /// 为服务账号创建长期 Service Account Key。使用组织 API Key 认证。<br/>
        /// - 明文 `token` 只在创建或轮转成功响应中返回一次；查询列表只返回脱敏的 `tokenDisplay`，无法恢复明文 Token。<br/>
        /// - 长期 Key 应立即保存到服务端密钥系统，避免写入日志、URL、错误消息或源码。<br/>
        /// - 可用 Scope 请与 Qoder 实施团队确认（不支持的 Scope 返回 `400 ServiceAccountKeyScopeUnsupported`）；单个 Key 的 Scope 不得为空或重复，最多 20 个，每个最长 100 个字符。<br/>
        /// - 单个服务账号默认最多拥有 5 个有效且未过期的 Key（超出返回 `400 ServiceAccountKeyLimitExceeded`）；同一组织默认最多拥有 100 个有效服务账号、500 个有效且未过期的 Key（超出返回 `400 OrganizationServiceAccountKeyLimitExceeded`），实际限额以组织配置为准；已吊销或已过期的 Key 不计入上限。<br/>
        /// - 已归档服务账号不能创建 Key（`400 ServiceAccountArchived`）；Key 唯一性冲突返回 `409 ServiceAccountKeyAlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ServiceAccountKeyWithToken>> CreateServiceAccountKeyAsResponseAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.CreateServiceAccountKeyRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建长期 Key<br/>
        /// 为服务账号创建长期 Service Account Key。使用组织 API Key 认证。<br/>
        /// - 明文 `token` 只在创建或轮转成功响应中返回一次；查询列表只返回脱敏的 `tokenDisplay`，无法恢复明文 Token。<br/>
        /// - 长期 Key 应立即保存到服务端密钥系统，避免写入日志、URL、错误消息或源码。<br/>
        /// - 可用 Scope 请与 Qoder 实施团队确认（不支持的 Scope 返回 `400 ServiceAccountKeyScopeUnsupported`）；单个 Key 的 Scope 不得为空或重复，最多 20 个，每个最长 100 个字符。<br/>
        /// - 单个服务账号默认最多拥有 5 个有效且未过期的 Key（超出返回 `400 ServiceAccountKeyLimitExceeded`）；同一组织默认最多拥有 100 个有效服务账号、500 个有效且未过期的 Key（超出返回 `400 OrganizationServiceAccountKeyLimitExceeded`），实际限额以组织配置为准；已吊销或已过期的 Key 不计入上限。<br/>
        /// - 已归档服务账号不能创建 Key（`400 ServiceAccountArchived`）；Key 唯一性冲突返回 `409 ServiceAccountKeyAlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="name">
        /// 去除首尾空白后长度为 1 至 100。
        /// </param>
        /// <param name="scope">
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认。不得为空或重复，最多 20 个，每个最长 100 个字符。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间，必须是晚于当前时间的 RFC 3339 时间。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccountKeyWithToken> CreateServiceAccountKeyAsync(
            string organizationId,
            string serviceAccountId,
            string name,
            string scope,
            global::System.DateTime? expiresAt = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}