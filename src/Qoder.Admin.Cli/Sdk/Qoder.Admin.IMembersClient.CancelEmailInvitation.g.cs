#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 撤销邮件邀请<br/>
        /// 仅可撤销 `PENDING` 邀请。撤销后邀请失效，记录保留为 `CANCELLED`。无需请求体。<br/>
        /// 受组织套餐限制（套餐过期、暂停、取消或为已生效的免费套餐时返回 403 `OrganizationPlanExpired`）。<br/>
        /// 错误码：400 `OrgEmailInvitationCannotCancel`（邀请不是 `PENDING` 状态）、`OrgEmailInvitationOrgMismatch`（邀请不属于指定组织）、`InvalidParameter`（邀请 ID 无效）；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CancelEmailInvitationResponse> CancelEmailInvitationAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 撤销邮件邀请<br/>
        /// 仅可撤销 `PENDING` 邀请。撤销后邀请失效，记录保留为 `CANCELLED`。无需请求体。<br/>
        /// 受组织套餐限制（套餐过期、暂停、取消或为已生效的免费套餐时返回 403 `OrganizationPlanExpired`）。<br/>
        /// 错误码：400 `OrgEmailInvitationCannotCancel`（邀请不是 `PENDING` 状态）、`OrgEmailInvitationOrgMismatch`（邀请不属于指定组织）、`InvalidParameter`（邀请 ID 无效）；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.CancelEmailInvitationResponse>> CancelEmailInvitationAsResponseAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}