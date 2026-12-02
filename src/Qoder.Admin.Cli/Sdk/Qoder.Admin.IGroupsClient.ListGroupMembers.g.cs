#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 列出群组成员<br/>
        /// 列出群组成员。群组成员对象不会返回成员角色或计费组，如需这些字段请使用成员 API。<br/>
        /// 最后一页会省略 `nextToken`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListGroupMembersResponse> ListGroupMembersAsync(
            string organizationId,
            string groupId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出群组成员<br/>
        /// 列出群组成员。群组成员对象不会返回成员角色或计费组，如需这些字段请使用成员 API。<br/>
        /// 最后一页会省略 `nextToken`。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListGroupMembersResponse>> ListGroupMembersAsResponseAsync(
            string organizationId,
            string groupId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}