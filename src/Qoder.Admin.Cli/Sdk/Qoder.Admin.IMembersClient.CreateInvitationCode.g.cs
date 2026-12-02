#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 创建邀请码<br/>
        /// 创建邀请码。需先开启邀请链接，最多可保留 20 个有效邀请码。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`operatorUserId` 缺失或无效<br/>
        /// - 400 `BadRequest`：`expiresAt` 无效或不是未来时间<br/>
        /// - 400 `OrgInvitationCodeLimitExceed`：有效邀请码数量已达上限<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateInvitationCodeResponse> CreateInvitationCodeAsync(
            string organizationId,

            global::Qoder.Admin.CreateInvitationCodeRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建邀请码<br/>
        /// 创建邀请码。需先开启邀请链接，最多可保留 20 个有效邀请码。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`operatorUserId` 缺失或无效<br/>
        /// - 400 `BadRequest`：`expiresAt` 无效或不是未来时间<br/>
        /// - 400 `OrgInvitationCodeLimitExceed`：有效邀请码数量已达上限<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.CreateInvitationCodeResponse>> CreateInvitationCodeAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateInvitationCodeRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建邀请码<br/>
        /// 创建邀请码。需先开启邀请链接，最多可保留 20 个有效邀请码。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：<br/>
        /// - 400 `InvalidParameter`：`operatorUserId` 缺失或无效<br/>
        /// - 400 `BadRequest`：`expiresAt` 无效或不是未来时间<br/>
        /// - 400 `OrgInvitationCodeLimitExceed`：有效邀请码数量已达上限<br/>
        /// - 403 `Forbidden`：用户不是本组织有效管理员
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="operatorUserId">
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </param>
        /// <param name="expiresAt">
        /// 未来的 RFC 3339 时间戳。省略或传 `null` 表示永不过期。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.CreateInvitationCodeResponse> CreateInvitationCodeAsync(
            string organizationId,
            string operatorUserId,
            global::System.DateTime? expiresAt = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}