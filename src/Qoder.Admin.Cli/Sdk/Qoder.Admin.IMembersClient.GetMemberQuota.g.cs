#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 获取成员用量<br/>
        /// 查询指定成员的完整使用情况，包括 Plan 配额、资源包配额、总计配额，以及成员共享额度上限和用量。<br/>
        /// - `sharedQuota` 表示成员共享额度上限和用量，`-1` 表示不限制。<br/>
        /// - `status` 为 `restricted` 表示成员使用受限。<br/>
        /// - 成员没有资源包时，`resourcePackageQuota` 不返回。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MemberQuota> GetMemberQuotaAsync(
            string organizationId,
            string memberId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员用量<br/>
        /// 查询指定成员的完整使用情况，包括 Plan 配额、资源包配额、总计配额，以及成员共享额度上限和用量。<br/>
        /// - `sharedQuota` 表示成员共享额度上限和用量，`-1` 表示不限制。<br/>
        /// - `status` 为 `restricted` 表示成员使用受限。<br/>
        /// - 成员没有资源包时，`resourcePackageQuota` 不返回。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MemberQuota>> GetMemberQuotaAsResponseAsync(
            string organizationId,
            string memberId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}