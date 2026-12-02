#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 更新群组<br/>
        /// 仅手动管理的群组可更新（同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`）。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - `displayName` 去除首尾空格后不能为空；与已有的有效手动群组同名时可能返回 409 `AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Group> UpdateGroupAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.UpdateGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新群组<br/>
        /// 仅手动管理的群组可更新（同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`）。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - `displayName` 去除首尾空格后不能为空；与已有的有效手动群组同名时可能返回 409 `AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.Group>> UpdateGroupAsResponseAsync(
            string organizationId,
            string groupId,

            global::Qoder.Admin.UpdateGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新群组<br/>
        /// 仅手动管理的群组可更新（同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`）。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - `displayName` 去除首尾空格后不能为空；与已有的有效手动群组同名时可能返回 409 `AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="displayName">
        /// 新群组名称；去除首尾空格后不能为空。
        /// </param>
        /// <param name="description">
        /// 新描述；空字符串表示清空。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Group> UpdateGroupAsync(
            string organizationId,
            string groupId,
            string? displayName = default,
            string? description = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}