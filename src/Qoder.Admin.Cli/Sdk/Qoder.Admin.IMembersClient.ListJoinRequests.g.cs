#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 列出加入申请<br/>
        /// 查询加入该组织的申请。最后一页不返回 `nextToken`；无效的 `nextToken` 返回第一页。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status">
        /// 加入申请状态。
        /// </param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListJoinRequestsResponse> ListJoinRequestsAsync(
            string organizationId,
            global::Qoder.Admin.JoinRequestStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出加入申请<br/>
        /// 查询加入该组织的申请。最后一页不返回 `nextToken`；无效的 `nextToken` 返回第一页。<br/>
        /// 适用于 Global。请使用目标组织的 API Key，服务账号凭证不能调用。组织套餐须支持邀请功能。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status">
        /// 加入申请状态。
        /// </param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListJoinRequestsResponse>> ListJoinRequestsAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.JoinRequestStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}