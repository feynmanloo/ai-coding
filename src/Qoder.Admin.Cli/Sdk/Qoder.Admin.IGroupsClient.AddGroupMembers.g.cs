#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 添加群组成员<br/>
        /// 向手动管理的群组添加一个或多个组织用户。已有成员关系不会重复创建。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID（用户 ID，而非组织成员 ID）。重复或已加入的用户 ID 不会产生重复成员关系。<br/>
        /// - 系统会在变更成员关系前校验整批 ID；如任一 ID 格式错误或不是当前组织成员，请求返回 `400 BadRequest`，且不会添加任何成员关系。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。<br/>
        /// - `200 OK` 响应最多包含当前群组的前 20 名成员，且不包含分页字段；如需完整列表，请调用列出群组成员接口。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AddGroupMembersResponse> AddGroupMembersAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.AddGroupMembersRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加群组成员<br/>
        /// 向手动管理的群组添加一个或多个组织用户。已有成员关系不会重复创建。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID（用户 ID，而非组织成员 ID）。重复或已加入的用户 ID 不会产生重复成员关系。<br/>
        /// - 系统会在变更成员关系前校验整批 ID；如任一 ID 格式错误或不是当前组织成员，请求返回 `400 BadRequest`，且不会添加任何成员关系。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。<br/>
        /// - `200 OK` 响应最多包含当前群组的前 20 名成员，且不包含分页字段；如需完整列表，请调用列出群组成员接口。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.AddGroupMembersResponse>> AddGroupMembersAsResponseAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.AddGroupMembersRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加群组成员<br/>
        /// 向手动管理的群组添加一个或多个组织用户。已有成员关系不会重复创建。<br/>
        /// - `userIds` 必填，单次包含 1–100 个非空用户 ID（用户 ID，而非组织成员 ID）。重复或已加入的用户 ID 不会产生重复成员关系。<br/>
        /// - 系统会在变更成员关系前校验整批 ID；如任一 ID 格式错误或不是当前组织成员，请求返回 `400 BadRequest`，且不会添加任何成员关系。<br/>
        /// - 同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`。<br/>
        /// - `200 OK` 响应最多包含当前群组的前 20 名成员，且不包含分页字段；如需完整列表，请调用列出群组成员接口。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="userIds">
        /// 要添加的用户 ID（非组织成员 ID），1–100 个非空值。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AddGroupMembersResponse> AddGroupMembersAsync(
            string organizationId,
            string groupId,
            global::System.Collections.Generic.IList<string> userIds,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}