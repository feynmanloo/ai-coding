#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 删除成员<br/>
        /// 将成员从组织中移除。移除前会检查成员在当前计费周期内是否有使用量：有使用量时席位释放需等到周期结束；无使用量时席位可立即释放。<br/>
        /// 错误码：<br/>
        /// - 404 `UserNotTeamMember`：成员不属于该团队<br/>
        /// - 400 `InsufficientMembers`：组织成员数量不能低于最低要求
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.DeleteMemberResponse> DeleteMemberAsync(
            string organizationId,
            string memberId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除成员<br/>
        /// 将成员从组织中移除。移除前会检查成员在当前计费周期内是否有使用量：有使用量时席位释放需等到周期结束；无使用量时席位可立即释放。<br/>
        /// 错误码：<br/>
        /// - 404 `UserNotTeamMember`：成员不属于该团队<br/>
        /// - 400 `InsufficientMembers`：组织成员数量不能低于最低要求
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.DeleteMemberResponse>> DeleteMemberAsResponseAsync(
            string organizationId,
            string memberId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}