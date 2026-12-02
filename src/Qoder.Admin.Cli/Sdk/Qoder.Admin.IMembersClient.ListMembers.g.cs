#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 列出成员<br/>
        /// 分页获取组织下的成员列表，支持按用户 ID 或邮箱精确匹配。<br/>
        /// - `userId` 必须是非空的标准 UUID，不能与 `email` 同时使用（否则返回 `InvalidParameter`）。<br/>
        /// - 按 `userId` 或 `email` 精确匹配时，最多返回一个成员且不返回新的 `nextToken`；没有匹配成员时返回 `200 OK` 和空 `members` 数组。<br/>
        /// - 部分成员记录可能不返回 `email` 字段。<br/>
        /// - 未返回 `nextToken` 表示已到最后一页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <param name="includeDeleted"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListMembersResponse> ListMembersAsync(
            string organizationId,
            string? userId = default,
            string? email = default,
            string? includeDeleted = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出成员<br/>
        /// 分页获取组织下的成员列表，支持按用户 ID 或邮箱精确匹配。<br/>
        /// - `userId` 必须是非空的标准 UUID，不能与 `email` 同时使用（否则返回 `InvalidParameter`）。<br/>
        /// - 按 `userId` 或 `email` 精确匹配时，最多返回一个成员且不返回新的 `nextToken`；没有匹配成员时返回 `200 OK` 和空 `members` 数组。<br/>
        /// - 部分成员记录可能不返回 `email` 字段。<br/>
        /// - 未返回 `nextToken` 表示已到最后一页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <param name="includeDeleted"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListMembersResponse>> ListMembersAsResponseAsync(
            string organizationId,
            string? userId = default,
            string? email = default,
            string? includeDeleted = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}