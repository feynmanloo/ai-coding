#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 删除邮件邀请<br/>
        /// 无需请求体，可删除任意状态的邀请记录。待接受的邀请同时失效。删除 `JOINED` 记录不会移除组织成员；移除成员请使用「删除成员」。<br/>
        /// 受组织套餐限制（403 `OrganizationPlanExpired`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.DeleteEmailInvitationResponse> DeleteEmailInvitationAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除邮件邀请<br/>
        /// 无需请求体，可删除任意状态的邀请记录。待接受的邀请同时失效。删除 `JOINED` 记录不会移除组织成员；移除成员请使用「删除成员」。<br/>
        /// 受组织套餐限制（403 `OrganizationPlanExpired`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.DeleteEmailInvitationResponse>> DeleteEmailInvitationAsResponseAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}