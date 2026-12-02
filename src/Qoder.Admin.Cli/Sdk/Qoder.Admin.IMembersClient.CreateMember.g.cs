#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 创建成员<br/>
        /// 创建新用户并加入当前组织，自动分配席位。邮箱未注册时创建新账号；邮箱已注册且当前未加入任何组织时，复用已有账号，不修改已有账号的密码。<br/>
        /// 通过邮件邀请用户自行注册或登录并加入组织，请使用「批量创建邮件邀请」。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`email` 或 `name` 缺失或非法<br/>
        /// - 400 `InvalidPassword`：密码缺失或不符合强度要求<br/>
        /// - 400 `InvalidRole`：角色不是 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`<br/>
        /// - 400 `EmailDomainRequired`：组织未配置已验证且启用的邮箱域名<br/>
        /// - 400 `EmailDomainNotSupported`：邮箱域名未在组织中启用<br/>
        /// - 400 `InsufficientSeats`：组织没有可用席位<br/>
        /// - 409 `EmailAlreadyExists`：邮箱已经注册<br/>
        /// - 409 `OrgInvitationUserAlreadyInOrg`：用户已是本组织成员<br/>
        /// - 409 `OrgInvitationUserInOtherOrg`：用户已是其他组织成员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateMemberResponse> CreateMemberAsync(
            string organizationId,

            global::Qoder.Admin.CreateMemberRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建成员<br/>
        /// 创建新用户并加入当前组织，自动分配席位。邮箱未注册时创建新账号；邮箱已注册且当前未加入任何组织时，复用已有账号，不修改已有账号的密码。<br/>
        /// 通过邮件邀请用户自行注册或登录并加入组织，请使用「批量创建邮件邀请」。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`email` 或 `name` 缺失或非法<br/>
        /// - 400 `InvalidPassword`：密码缺失或不符合强度要求<br/>
        /// - 400 `InvalidRole`：角色不是 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`<br/>
        /// - 400 `EmailDomainRequired`：组织未配置已验证且启用的邮箱域名<br/>
        /// - 400 `EmailDomainNotSupported`：邮箱域名未在组织中启用<br/>
        /// - 400 `InsufficientSeats`：组织没有可用席位<br/>
        /// - 409 `EmailAlreadyExists`：邮箱已经注册<br/>
        /// - 409 `OrgInvitationUserAlreadyInOrg`：用户已是本组织成员<br/>
        /// - 409 `OrgInvitationUserInOtherOrg`：用户已是其他组织成员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.CreateMemberResponse>> CreateMemberAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateMemberRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建成员<br/>
        /// 创建新用户并加入当前组织，自动分配席位。邮箱未注册时创建新账号；邮箱已注册且当前未加入任何组织时，复用已有账号，不修改已有账号的密码。<br/>
        /// 通过邮件邀请用户自行注册或登录并加入组织，请使用「批量创建邮件邀请」。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`email` 或 `name` 缺失或非法<br/>
        /// - 400 `InvalidPassword`：密码缺失或不符合强度要求<br/>
        /// - 400 `InvalidRole`：角色不是 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`<br/>
        /// - 400 `EmailDomainRequired`：组织未配置已验证且启用的邮箱域名<br/>
        /// - 400 `EmailDomainNotSupported`：邮箱域名未在组织中启用<br/>
        /// - 400 `InsufficientSeats`：组织没有可用席位<br/>
        /// - 409 `EmailAlreadyExists`：邮箱已经注册<br/>
        /// - 409 `OrgInvitationUserAlreadyInOrg`：用户已是本组织成员<br/>
        /// - 409 `OrgInvitationUserInOtherOrg`：用户已是其他组织成员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="email">
        /// 新用户邮箱，邮箱域名必须已在组织中验证并启用。
        /// </param>
        /// <param name="name">
        /// 用户和成员展示名。
        /// </param>
        /// <param name="password">
        /// 初始密码，必须满足密码强度要求且不会在响应中返回。
        /// </param>
        /// <param name="role">
        /// 成员角色，可选 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateMemberResponse> CreateMemberAsync(
            string organizationId,
            string email,
            string name,
            string password,
            global::Qoder.Admin.MemberRole? role = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}