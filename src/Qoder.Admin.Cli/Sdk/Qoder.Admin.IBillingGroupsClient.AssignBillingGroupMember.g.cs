#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 分配单个成员<br/>
        /// 分配或重新分配一个组织成员到计费组。适用版本：Enterprise。<br/>
        /// - 一个成员同一时间最多属于一个计费组。<br/>
        /// - 将 `billingGroupId` 设为 `unassigned`，可清除成员的明确计费组归属。<br/>
        /// - 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 重新分配只会改变当前归属；已经产生的用量仍归属于消耗 Credits 时记录的计费组。<br/>
        /// - 计费组或成员不存在时返回 `404 NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> AssignBillingGroupMemberAsync(
            string organizationId,

            global::Qoder.Admin.AssignBillingGroupMemberRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 分配单个成员<br/>
        /// 分配或重新分配一个组织成员到计费组。适用版本：Enterprise。<br/>
        /// - 一个成员同一时间最多属于一个计费组。<br/>
        /// - 将 `billingGroupId` 设为 `unassigned`，可清除成员的明确计费组归属。<br/>
        /// - 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 重新分配只会改变当前归属；已经产生的用量仍归属于消耗 Credits 时记录的计费组。<br/>
        /// - 计费组或成员不存在时返回 `404 NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.EmptyObject>> AssignBillingGroupMemberAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.AssignBillingGroupMemberRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 分配单个成员<br/>
        /// 分配或重新分配一个组织成员到计费组。适用版本：Enterprise。<br/>
        /// - 一个成员同一时间最多属于一个计费组。<br/>
        /// - 将 `billingGroupId` 设为 `unassigned`，可清除成员的明确计费组归属。<br/>
        /// - 使用用户 ID（成员 API 返回的 `userId`），而不是组织成员 ID。<br/>
        /// - 重新分配只会改变当前归属；已经产生的用量仍归属于消耗 Credits 时记录的计费组。<br/>
        /// - 计费组或成员不存在时返回 `404 NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userId">
        /// 组织成员对应的用户 UUID（非组织成员 ID）。
        /// </param>
        /// <param name="billingGroupId">
        /// 目标计费组 ID，或 `unassigned`（清除明确归属）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> AssignBillingGroupMemberAsync(
            string organizationId,
            string userId,
            string billingGroupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}