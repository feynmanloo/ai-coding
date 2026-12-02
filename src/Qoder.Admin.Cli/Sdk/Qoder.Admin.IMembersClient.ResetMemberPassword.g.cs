#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 重置成员密码<br/>
        /// 重置成员密码，并使旧会话和令牌失效。使用目标组织的 API Key；服务账号凭证不能调用。<br/>
        /// 仅支持本组织未删除且状态有效的成员。登录邮箱域名须由本组织验证并启用；账号须已设置本地密码，且当前策略允许密码登录。不发送密码邮件。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：参数无效或密码强度不足<br/>
        /// - 403 `OrgEmailDomainNotVerified`：邮箱域名不属于本组织、未验证或未启用<br/>
        /// - 403 `PasswordLoginUnsupported`：账号不支持本地密码登录<br/>
        /// - 404 `MemberNotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 409 `SessionRevocationIncomplete`：密码已更新，但旧会话或令牌撤销不完整<br/>
        /// - 503 `PasswordResetResultUnknown`：无法确认重置结果<br/>
        /// 遇到 409、503 或请求超时，不要自动重试；请记录 `requestId` 并联系技术支持核实结果。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ResetMemberPasswordResponse> ResetMemberPasswordAsync(
            string organizationId,

            global::Qoder.Admin.ResetMemberPasswordRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 重置成员密码<br/>
        /// 重置成员密码，并使旧会话和令牌失效。使用目标组织的 API Key；服务账号凭证不能调用。<br/>
        /// 仅支持本组织未删除且状态有效的成员。登录邮箱域名须由本组织验证并启用；账号须已设置本地密码，且当前策略允许密码登录。不发送密码邮件。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：参数无效或密码强度不足<br/>
        /// - 403 `OrgEmailDomainNotVerified`：邮箱域名不属于本组织、未验证或未启用<br/>
        /// - 403 `PasswordLoginUnsupported`：账号不支持本地密码登录<br/>
        /// - 404 `MemberNotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 409 `SessionRevocationIncomplete`：密码已更新，但旧会话或令牌撤销不完整<br/>
        /// - 503 `PasswordResetResultUnknown`：无法确认重置结果<br/>
        /// 遇到 409、503 或请求超时，不要自动重试；请记录 `requestId` 并联系技术支持核实结果。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ResetMemberPasswordResponse>> ResetMemberPasswordAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.ResetMemberPasswordRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 重置成员密码<br/>
        /// 重置成员密码，并使旧会话和令牌失效。使用目标组织的 API Key；服务账号凭证不能调用。<br/>
        /// 仅支持本组织未删除且状态有效的成员。登录邮箱域名须由本组织验证并启用；账号须已设置本地密码，且当前策略允许密码登录。不发送密码邮件。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：参数无效或密码强度不足<br/>
        /// - 403 `OrgEmailDomainNotVerified`：邮箱域名不属于本组织、未验证或未启用<br/>
        /// - 403 `PasswordLoginUnsupported`：账号不支持本地密码登录<br/>
        /// - 404 `MemberNotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 409 `SessionRevocationIncomplete`：密码已更新，但旧会话或令牌撤销不完整<br/>
        /// - 503 `PasswordResetResultUnknown`：无法确认重置结果<br/>
        /// 遇到 409、503 或请求超时，不要自动重试；请记录 `requestId` 并联系技术支持核实结果。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="email">
        /// 成员实际使用的登录邮箱，精确匹配。
        /// </param>
        /// <param name="newPassword">
        /// 8～72 个 ASCII 字符，包含大写、小写、数字和特殊字符；仅允许 `!` 至 `~`，不允许空格。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ResetMemberPasswordResponse> ResetMemberPasswordAsync(
            string organizationId,
            string email,
            string newPassword,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}