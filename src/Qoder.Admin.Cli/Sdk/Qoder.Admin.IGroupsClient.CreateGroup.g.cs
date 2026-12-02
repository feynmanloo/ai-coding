#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 创建群组<br/>
        /// 创建手动管理的群组。<br/>
        /// - `displayName` 会去除首尾空格，且不能为空。群组名不得与已有的有效手动群组冲突（否则 409 `AlreadyExists`）。<br/>
        /// - 省略 `userIds` 或传空数组可创建无成员群组；重复用户 ID 会自动去重。<br/>
        /// - 如任一 ID 无效或不是当前组织成员，请求会失败且不会创建群组。<br/>
        /// - `userIds` 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 适用版本：Enterprise；未开通群组能力返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Group> CreateGroupAsync(
            string organizationId,

            global::Qoder.Admin.CreateGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建群组<br/>
        /// 创建手动管理的群组。<br/>
        /// - `displayName` 会去除首尾空格，且不能为空。群组名不得与已有的有效手动群组冲突（否则 409 `AlreadyExists`）。<br/>
        /// - 省略 `userIds` 或传空数组可创建无成员群组；重复用户 ID 会自动去重。<br/>
        /// - 如任一 ID 无效或不是当前组织成员，请求会失败且不会创建群组。<br/>
        /// - `userIds` 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 适用版本：Enterprise；未开通群组能力返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.Group>> CreateGroupAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建群组<br/>
        /// 创建手动管理的群组。<br/>
        /// - `displayName` 会去除首尾空格，且不能为空。群组名不得与已有的有效手动群组冲突（否则 409 `AlreadyExists`）。<br/>
        /// - 省略 `userIds` 或传空数组可创建无成员群组；重复用户 ID 会自动去重。<br/>
        /// - 如任一 ID 无效或不是当前组织成员，请求会失败且不会创建群组。<br/>
        /// - `userIds` 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 适用版本：Enterprise；未开通群组能力返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="displayName">
        /// 群组名称；会去除首尾空格，且不能为空。
        /// </param>
        /// <param name="description">
        /// 群组描述。
        /// </param>
        /// <param name="userIds">
        /// 创建群组时同时加入的用户 UUID（用户 ID，非组织成员 ID），单次最多 100 项；重复 ID 自动去重。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.Group> CreateGroupAsync(
            string organizationId,
            string displayName,
            string? description = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}