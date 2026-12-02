#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 批量创建邮件邀请<br/>
        /// 邀请用户加入组织。当前通过邮件发送邀请，被邀请人通过邮件链接注册或登录后接受邀请。<br/>
        /// 前置条件：<br/>
        /// - 创建、撤销、重发和删除邀请均受组织套餐限制。套餐过期、暂停、取消，或当前为已生效的免费套餐时，写操作会被拒绝（403 `OrganizationPlanExpired`）；列表查询仍可使用。<br/>
        /// - 创建邀请时还需有可分配的席位。发送邀请不会预留席位，接受邀请时仍会检查并分配席位。<br/>
        /// - 邮箱域名已由其他组织管理时，不能向该邮箱发送邀请。若部署启用了邮箱域名校验（默认关闭），目标组织还须有已验证且启用的邮箱域名，受邀邮箱须与之匹配。<br/>
        /// 支持部分成功。每个邮箱的失败原因放在 `failedEmails` 中；即使所有邮箱都失败，也可能返回 `200 OK`。请求参数或组织前置条件不满足时，整个请求返回错误。<br/>
        /// 根据 `reason` 解决失败原因后，通过创建接口重新提交需要重试的邮箱。不要重复提交已成功项；已有待接受邀请时，使用重发接口。<br/>
        /// 请求级错误码：400 `BadRequest`、`InvalidParameter`（邮箱列表为空、邀请人无效；`inviterId is required` 表示需显式传入邀请人）、`OrgEmailInvitationInviterNotFound`、`OrgEmailInvitationBatchSizeExceeded`、`OrgInvitationInsufficientSeats`、`OrgEmailInvitationNoVerifiedDomain`；403 `Forbidden`、`OrganizationPlanExpired`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchCreateEmailInvitationsResponse> BatchCreateEmailInvitationsAsync(
            string organizationId,

            global::Qoder.Admin.BatchCreateEmailInvitationsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量创建邮件邀请<br/>
        /// 邀请用户加入组织。当前通过邮件发送邀请，被邀请人通过邮件链接注册或登录后接受邀请。<br/>
        /// 前置条件：<br/>
        /// - 创建、撤销、重发和删除邀请均受组织套餐限制。套餐过期、暂停、取消，或当前为已生效的免费套餐时，写操作会被拒绝（403 `OrganizationPlanExpired`）；列表查询仍可使用。<br/>
        /// - 创建邀请时还需有可分配的席位。发送邀请不会预留席位，接受邀请时仍会检查并分配席位。<br/>
        /// - 邮箱域名已由其他组织管理时，不能向该邮箱发送邀请。若部署启用了邮箱域名校验（默认关闭），目标组织还须有已验证且启用的邮箱域名，受邀邮箱须与之匹配。<br/>
        /// 支持部分成功。每个邮箱的失败原因放在 `failedEmails` 中；即使所有邮箱都失败，也可能返回 `200 OK`。请求参数或组织前置条件不满足时，整个请求返回错误。<br/>
        /// 根据 `reason` 解决失败原因后，通过创建接口重新提交需要重试的邮箱。不要重复提交已成功项；已有待接受邀请时，使用重发接口。<br/>
        /// 请求级错误码：400 `BadRequest`、`InvalidParameter`（邮箱列表为空、邀请人无效；`inviterId is required` 表示需显式传入邀请人）、`OrgEmailInvitationInviterNotFound`、`OrgEmailInvitationBatchSizeExceeded`、`OrgInvitationInsufficientSeats`、`OrgEmailInvitationNoVerifiedDomain`；403 `Forbidden`、`OrganizationPlanExpired`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BatchCreateEmailInvitationsResponse>> BatchCreateEmailInvitationsAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.BatchCreateEmailInvitationsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量创建邮件邀请<br/>
        /// 邀请用户加入组织。当前通过邮件发送邀请，被邀请人通过邮件链接注册或登录后接受邀请。<br/>
        /// 前置条件：<br/>
        /// - 创建、撤销、重发和删除邀请均受组织套餐限制。套餐过期、暂停、取消，或当前为已生效的免费套餐时，写操作会被拒绝（403 `OrganizationPlanExpired`）；列表查询仍可使用。<br/>
        /// - 创建邀请时还需有可分配的席位。发送邀请不会预留席位，接受邀请时仍会检查并分配席位。<br/>
        /// - 邮箱域名已由其他组织管理时，不能向该邮箱发送邀请。若部署启用了邮箱域名校验（默认关闭），目标组织还须有已验证且启用的邮箱域名，受邀邮箱须与之匹配。<br/>
        /// 支持部分成功。每个邮箱的失败原因放在 `failedEmails` 中；即使所有邮箱都失败，也可能返回 `200 OK`。请求参数或组织前置条件不满足时，整个请求返回错误。<br/>
        /// 根据 `reason` 解决失败原因后，通过创建接口重新提交需要重试的邮箱。不要重复提交已成功项；已有待接受邀请时，使用重发接口。<br/>
        /// 请求级错误码：400 `BadRequest`、`InvalidParameter`（邮箱列表为空、邀请人无效；`inviterId is required` 表示需显式传入邀请人）、`OrgEmailInvitationInviterNotFound`、`OrgEmailInvitationBatchSizeExceeded`、`OrgInvitationInsufficientSeats`、`OrgEmailInvitationNoVerifiedDomain`；403 `Forbidden`、`OrganizationPlanExpired`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="emails">
        /// 每批 1 至 3000 个邮箱。去除首尾空白并转为小写；空字符串被忽略，处理后为空则报错。
        /// </param>
        /// <param name="role">
        /// `org_member` 或 `org_admin`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </param>
        /// <param name="inviterId">
        /// 邀请人的用户 UUID，须为本组织有效管理员（`org_admin` 或 `org_config_admin`），使用成员的 `userId`。省略时使用组织创建者；创建者信息缺失或不符合管理员资格时须显式提供。
        /// </param>
        /// <param name="expiresInHours">
        /// 有效期小时数，24 至 720；省略或超出该范围的 int32 值使用 168（7 天）；小数或超出 int32 范围的值会使请求体解析失败。<br/>
        /// Default Value: 168
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchCreateEmailInvitationsResponse> BatchCreateEmailInvitationsAsync(
            string organizationId,
            global::System.Collections.Generic.IList<string> emails,
            global::Qoder.Admin.EmailInvitationRole? role = default,
            string? inviterId = default,
            int? expiresInHours = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}