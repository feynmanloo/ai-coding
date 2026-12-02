#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 移除群组成员<br/>
        /// 从手动管理的群组中删除一个或多个成员关系，不会将用户从组织中删除。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID。<br/>
        /// - 该接口在 `DELETE` 请求中携带 JSON 请求体，请确保 HTTP 客户端和代理不会丢弃请求体。<br/>
        /// - 如任一 ID 格式错误，请求返回 `400 BadRequest`，且不会移除任何成员关系。格式有效但不是组织成员或不在该群组中的用户 ID 不会产生影响；同一请求中其他匹配的成员关系仍会被移除。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> RemoveGroupMembersAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.RemoveGroupMembersRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 移除群组成员<br/>
        /// 从手动管理的群组中删除一个或多个成员关系，不会将用户从组织中删除。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID。<br/>
        /// - 该接口在 `DELETE` 请求中携带 JSON 请求体，请确保 HTTP 客户端和代理不会丢弃请求体。<br/>
        /// - 如任一 ID 格式错误，请求返回 `400 BadRequest`，且不会移除任何成员关系。格式有效但不是组织成员或不在该群组中的用户 ID 不会产生影响；同一请求中其他匹配的成员关系仍会被移除。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.EmptyObject>> RemoveGroupMembersAsResponseAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.RemoveGroupMembersRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 移除群组成员<br/>
        /// 从手动管理的群组中删除一个或多个成员关系，不会将用户从组织中删除。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID。<br/>
        /// - 该接口在 `DELETE` 请求中携带 JSON 请求体，请确保 HTTP 客户端和代理不会丢弃请求体。<br/>
        /// - 如任一 ID 格式错误，请求返回 `400 BadRequest`，且不会移除任何成员关系。格式有效但不是组织成员或不在该群组中的用户 ID 不会产生影响；同一请求中其他匹配的成员关系仍会被移除。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="userIds">
        /// 要移除的用户 ID，1–100 个非空值。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> RemoveGroupMembersAsync(
            string organizationId,
            string groupId,
            global::System.Collections.Generic.IList<string> userIds,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}