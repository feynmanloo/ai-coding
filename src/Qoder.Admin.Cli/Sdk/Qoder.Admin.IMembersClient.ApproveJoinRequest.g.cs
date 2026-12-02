#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 通过加入申请<br/>
        /// 通过状态为 `PENDING` 的申请并创建组织成员。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 审批和成员创建均成功时才返回 200。若响应提示 `approval may already be recorded` 或 `approval recorded but member creation is incomplete`，请先查询申请和成员状态，再决定是否重试。遇到这些错误或请求超时时，请勿自动重试。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidRole`：角色缺失或无效<br/>
        /// - 400 `InvalidParameter`：管理员用户 ID 缺失或无效<br/>
        /// - 400 `OrgInvitationRequestNotPending`：申请已处理<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ApproveJoinRequestResponse> ApproveJoinRequestAsync(
            string organizationId,
            string invitationId,

            global::Qoder.Admin.ApproveJoinRequestRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 通过加入申请<br/>
        /// 通过状态为 `PENDING` 的申请并创建组织成员。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 审批和成员创建均成功时才返回 200。若响应提示 `approval may already be recorded` 或 `approval recorded but member creation is incomplete`，请先查询申请和成员状态，再决定是否重试。遇到这些错误或请求超时时，请勿自动重试。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidRole`：角色缺失或无效<br/>
        /// - 400 `InvalidParameter`：管理员用户 ID 缺失或无效<br/>
        /// - 400 `OrgInvitationRequestNotPending`：申请已处理<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ApproveJoinRequestResponse>> ApproveJoinRequestAsResponseAsync(
            string organizationId,
            string invitationId,

            global::Qoder.Admin.ApproveJoinRequestRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 通过加入申请<br/>
        /// 通过状态为 `PENDING` 的申请并创建组织成员。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 审批和成员创建均成功时才返回 200。若响应提示 `approval may already be recorded` 或 `approval recorded but member creation is incomplete`，请先查询申请和成员状态，再决定是否重试。遇到这些错误或请求超时时，请勿自动重试。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidRole`：角色缺失或无效<br/>
        /// - 400 `InvalidParameter`：管理员用户 ID 缺失或无效<br/>
        /// - 400 `OrgInvitationRequestNotPending`：申请已处理<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="invitationId"></param>
        /// <param name="role">
        /// 分配给申请人的角色：`org_member`、`org_admin`、`org_config_admin` 或 `org_directory`。
        /// </param>
        /// <param name="operatorUserId">
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ApproveJoinRequestResponse> ApproveJoinRequestAsync(
            string organizationId,
            string invitationId,
            global::Qoder.Admin.MemberRole role,
            string operatorUserId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}