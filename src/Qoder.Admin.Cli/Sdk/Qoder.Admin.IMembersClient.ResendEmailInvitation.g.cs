#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 重发邮件邀请<br/>
        /// 无需请求体，仅支持 `EXPIRED` 状态。受组织套餐限制（403 `OrganizationPlanExpired`）。<br/>
        /// - `EXPIRED`：创建新邀请，保留邮箱、角色和邀请人，重新检查创建前置条件。新邀请有新的 ID、链接和批次 ID，有效期为默认 168 小时。创建成功后尝试删除旧记录；旧记录删除失败不影响成功响应。后续操作使用响应中的新 ID。<br/>
        /// - 重发依据邀请的 `status` 分支处理，状态刷新可能有延迟。若 `expiresAt` 已过但仍返回 `PENDING`，不能重发；需要新邀请时，先通过列表查询确认状态已变为 `EXPIRED`。已撤销的邀请不能重发。<br/>
        /// - 发送失败不会作为该接口的错误返回，`200 OK` 不代表邮件已送达。<br/>
        /// 错误码：400 `OrgEmailInvitationStatusNotResendable`（不是 `EXPIRED` 状态）、`OrgEmailInvitationCannotResend`（过期邀请重建未成功）、`OrgEmailInvitationDomainOwnedByAnotherOrg`、`OrgEmailInvitationInviterNotFound`（原邀请人不存在）、`OrgEmailInvitationOrgMismatch`；订阅、席位等请求级失败直接返回对应错误码；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ResendEmailInvitationResponse> ResendEmailInvitationAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 重发邮件邀请<br/>
        /// 无需请求体，仅支持 `EXPIRED` 状态。受组织套餐限制（403 `OrganizationPlanExpired`）。<br/>
        /// - `EXPIRED`：创建新邀请，保留邮箱、角色和邀请人，重新检查创建前置条件。新邀请有新的 ID、链接和批次 ID，有效期为默认 168 小时。创建成功后尝试删除旧记录；旧记录删除失败不影响成功响应。后续操作使用响应中的新 ID。<br/>
        /// - 重发依据邀请的 `status` 分支处理，状态刷新可能有延迟。若 `expiresAt` 已过但仍返回 `PENDING`，不能重发；需要新邀请时，先通过列表查询确认状态已变为 `EXPIRED`。已撤销的邀请不能重发。<br/>
        /// - 发送失败不会作为该接口的错误返回，`200 OK` 不代表邮件已送达。<br/>
        /// 错误码：400 `OrgEmailInvitationStatusNotResendable`（不是 `EXPIRED` 状态）、`OrgEmailInvitationCannotResend`（过期邀请重建未成功）、`OrgEmailInvitationDomainOwnedByAnotherOrg`、`OrgEmailInvitationInviterNotFound`（原邀请人不存在）、`OrgEmailInvitationOrgMismatch`；订阅、席位等请求级失败直接返回对应错误码；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ResendEmailInvitationResponse>> ResendEmailInvitationAsResponseAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}