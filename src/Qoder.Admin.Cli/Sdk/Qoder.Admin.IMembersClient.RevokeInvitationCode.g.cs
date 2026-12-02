#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 撤销邀请码<br/>
        /// 撤销邀请码，已有申请和成员不受影响。无需请求体。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：404 `NotFound`（邀请码不存在或属于其他组织）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="code"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> RevokeInvitationCodeAsync(
            string organizationId,
            string code,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 撤销邀请码<br/>
        /// 撤销邀请码，已有申请和成员不受影响。无需请求体。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。<br/>
        /// 错误码：404 `NotFound`（邀请码不存在或属于其他组织）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="code"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.EmptyObject>> RevokeInvitationCodeAsResponseAsync(
            string organizationId,
            string code,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}