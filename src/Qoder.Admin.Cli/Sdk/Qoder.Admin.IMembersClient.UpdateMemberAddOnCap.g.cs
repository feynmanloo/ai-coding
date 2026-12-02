#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 更新成员 Add-On Cap<br/>
        /// 更新成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 错误码：400 `InvalidAddOnCapFormat`（addOnCap 格式无效）；404 `UserNotTeamMember`（成员不属于该团队）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MemberAddOnCap> UpdateMemberAddOnCapAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberAddOnCapRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员 Add-On Cap<br/>
        /// 更新成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 错误码：400 `InvalidAddOnCapFormat`（addOnCap 格式无效）；404 `UserNotTeamMember`（成员不属于该团队）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MemberAddOnCap>> UpdateMemberAddOnCapAsResponseAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberAddOnCapRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员 Add-On Cap<br/>
        /// 更新成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 错误码：400 `InvalidAddOnCapFormat`（addOnCap 格式无效）；404 `UserNotTeamMember`（成员不属于该团队）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="addOnCap">
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MemberAddOnCap> UpdateMemberAddOnCapAsync(
            string organizationId,
            string memberId,
            long? addOnCap = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}