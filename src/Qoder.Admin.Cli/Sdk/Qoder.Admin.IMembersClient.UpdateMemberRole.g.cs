#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 更新成员角色<br/>
        /// 将组织成员的角色设置为组织管理员、组织成员、Config Admin 或 Directory。适用于 CN / Global、Teams / Enterprise，复用管理台使用的 IAM 角色变更能力。<br/>
        /// 认证：API Key 必须属于路径指定的组织；服务账号凭证不能调用此接口。`member_id` 必须属于该组织。<br/>
        /// `role` 不可省略、为 `null` 或为空字符串。不支持已废弃的 `org_free_member` 或其他角色。重复设置非计费角色时仍会执行 IAM 权益回收，可用于重试未完成的回收。<br/>
        /// 业务限制：<br/>
        /// - 至少保留一名管理员（包括组织管理员和 Config Admin），具体角色切换限制与 Dashboard 共用 IAM 校验。<br/>
        /// - 已移除的成员不能变更角色；其他不可用成员状态由 IAM 拒绝。<br/>
        /// - Teams 升级 Enterprise 待生效期间禁止变更角色。<br/>
        /// - Config Admin 和 Directory 的新分配要求组织已开启 DirectoryRole 灰度，未开启时返回 403。两者为非计费角色，切换后沿用 IAM 释放席位、清理计费权益及撤销会话的流程；转回计费角色需有可用席位，失败时沿用 IAM 补偿流程。特殊账号限制与 Dashboard 一致。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、成员 ID 无效或成员状态不允许变更<br/>
        /// - 400 `InvalidRole`：角色缺失或不在允许范围内<br/>
        /// - 400 `OrgMemberAdminCountLacked`：不能移除最后一名管理员角色<br/>
        /// - 400 `OrganizationPendingUpgrade`：组织正在等待 Teams 升级 Enterprise 生效<br/>
        /// - 401 `Unauthorized`：凭证缺失或无效<br/>
        /// - 403 `Forbidden`：凭证无权限，或目标新角色未开启组织灰度<br/>
        /// - 404 `UserNotTeamMember`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误<br/>
        /// 其他 IAM 业务错误沿用标准 OpenAPI 错误响应。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Member> UpdateMemberRoleAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberRoleRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员角色<br/>
        /// 将组织成员的角色设置为组织管理员、组织成员、Config Admin 或 Directory。适用于 CN / Global、Teams / Enterprise，复用管理台使用的 IAM 角色变更能力。<br/>
        /// 认证：API Key 必须属于路径指定的组织；服务账号凭证不能调用此接口。`member_id` 必须属于该组织。<br/>
        /// `role` 不可省略、为 `null` 或为空字符串。不支持已废弃的 `org_free_member` 或其他角色。重复设置非计费角色时仍会执行 IAM 权益回收，可用于重试未完成的回收。<br/>
        /// 业务限制：<br/>
        /// - 至少保留一名管理员（包括组织管理员和 Config Admin），具体角色切换限制与 Dashboard 共用 IAM 校验。<br/>
        /// - 已移除的成员不能变更角色；其他不可用成员状态由 IAM 拒绝。<br/>
        /// - Teams 升级 Enterprise 待生效期间禁止变更角色。<br/>
        /// - Config Admin 和 Directory 的新分配要求组织已开启 DirectoryRole 灰度，未开启时返回 403。两者为非计费角色，切换后沿用 IAM 释放席位、清理计费权益及撤销会话的流程；转回计费角色需有可用席位，失败时沿用 IAM 补偿流程。特殊账号限制与 Dashboard 一致。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、成员 ID 无效或成员状态不允许变更<br/>
        /// - 400 `InvalidRole`：角色缺失或不在允许范围内<br/>
        /// - 400 `OrgMemberAdminCountLacked`：不能移除最后一名管理员角色<br/>
        /// - 400 `OrganizationPendingUpgrade`：组织正在等待 Teams 升级 Enterprise 生效<br/>
        /// - 401 `Unauthorized`：凭证缺失或无效<br/>
        /// - 403 `Forbidden`：凭证无权限，或目标新角色未开启组织灰度<br/>
        /// - 404 `UserNotTeamMember`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误<br/>
        /// 其他 IAM 业务错误沿用标准 OpenAPI 错误响应。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.Member>> UpdateMemberRoleAsResponseAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberRoleRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员角色<br/>
        /// 将组织成员的角色设置为组织管理员、组织成员、Config Admin 或 Directory。适用于 CN / Global、Teams / Enterprise，复用管理台使用的 IAM 角色变更能力。<br/>
        /// 认证：API Key 必须属于路径指定的组织；服务账号凭证不能调用此接口。`member_id` 必须属于该组织。<br/>
        /// `role` 不可省略、为 `null` 或为空字符串。不支持已废弃的 `org_free_member` 或其他角色。重复设置非计费角色时仍会执行 IAM 权益回收，可用于重试未完成的回收。<br/>
        /// 业务限制：<br/>
        /// - 至少保留一名管理员（包括组织管理员和 Config Admin），具体角色切换限制与 Dashboard 共用 IAM 校验。<br/>
        /// - 已移除的成员不能变更角色；其他不可用成员状态由 IAM 拒绝。<br/>
        /// - Teams 升级 Enterprise 待生效期间禁止变更角色。<br/>
        /// - Config Admin 和 Directory 的新分配要求组织已开启 DirectoryRole 灰度，未开启时返回 403。两者为非计费角色，切换后沿用 IAM 释放席位、清理计费权益及撤销会话的流程；转回计费角色需有可用席位，失败时沿用 IAM 补偿流程。特殊账号限制与 Dashboard 一致。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、成员 ID 无效或成员状态不允许变更<br/>
        /// - 400 `InvalidRole`：角色缺失或不在允许范围内<br/>
        /// - 400 `OrgMemberAdminCountLacked`：不能移除最后一名管理员角色<br/>
        /// - 400 `OrganizationPendingUpgrade`：组织正在等待 Teams 升级 Enterprise 生效<br/>
        /// - 401 `Unauthorized`：凭证缺失或无效<br/>
        /// - 403 `Forbidden`：凭证无权限，或目标新角色未开启组织灰度<br/>
        /// - 404 `UserNotTeamMember`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误<br/>
        /// 其他 IAM 业务错误沿用标准 OpenAPI 错误响应。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="role">
        /// `org_admin`：组织管理员；`org_member`：组织成员；`org_config_admin`：Config Admin；`org_directory`：Directory。不可省略、为 `null` 或为空字符串。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Member> UpdateMemberRoleAsync(
            string organizationId,
            string memberId,
            global::Qoder.Admin.MemberRole role,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}