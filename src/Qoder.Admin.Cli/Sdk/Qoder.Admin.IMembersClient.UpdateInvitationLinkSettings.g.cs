#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 更新邀请链接设置<br/>
        /// 启用或关闭邀请链接。关闭后，已有邀请码和申请仍保留。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：400 `BadRequest`（`enabled` 缺失、为 `null` 或格式无效）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.InvitationLinkSettings> UpdateInvitationLinkSettingsAsync(
            string organizationId,

            global::Qoder.Admin.UpdateInvitationLinkSettingsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新邀请链接设置<br/>
        /// 启用或关闭邀请链接。关闭后，已有邀请码和申请仍保留。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：400 `BadRequest`（`enabled` 缺失、为 `null` 或格式无效）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.InvitationLinkSettings>> UpdateInvitationLinkSettingsAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.UpdateInvitationLinkSettingsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新邀请链接设置<br/>
        /// 启用或关闭邀请链接。关闭后，已有邀请码和申请仍保留。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：400 `BadRequest`（`enabled` 缺失、为 `null` 或格式无效）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="enabled">
        /// 是否启用邀请链接。必须显式传入，不接受 `null`。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.InvitationLinkSettings> UpdateInvitationLinkSettingsAsync(
            string organizationId,
            bool enabled,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}