#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 删除群组<br/>
        /// 仅手动管理的群组可删除（同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`）。<br/>
        /// 删除群组会删除其成员关系以及绑定到该群组的访问策略，但不会删除组织成员，也不会改变成员的计费组、个人用量上限或历史用量。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> DeleteGroupAsync(
            string organizationId,
            string groupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除群组<br/>
        /// 仅手动管理的群组可删除（同步或外部托管群组返回 400 `OrganizationGroupSCIMReadOnly`）。<br/>
        /// 删除群组会删除其成员关系以及绑定到该群组的访问策略，但不会删除组织成员，也不会改变成员的计费组、个人用量上限或历史用量。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="groupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.EmptyObject>> DeleteGroupAsResponseAsync(
            string organizationId,
            string groupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}