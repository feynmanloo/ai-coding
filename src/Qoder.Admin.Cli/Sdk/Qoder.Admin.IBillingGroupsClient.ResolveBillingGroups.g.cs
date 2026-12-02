#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 批量处理 Unassigned 成员<br/>
        /// 将 `Unassigned` 中的成员批量移至一个正式计费组。适用版本：Enterprise。<br/>
        /// - 与单成员分配接口不同，该接口不会重新分配已经属于其他正式计费组的成员，并会返回部分成功明细，而不是因单个成员失败而终止整个批次。<br/>
        /// - `userIds` 单次包含 1–100 个用户 ID，且不应包含重复值。<br/>
        /// - `billingGroupId` 必须指向正式计费组，不能为 `unassigned`。<br/>
        /// - 失败原因：`not_found`（用户不存在）、`not_in_org`（用户当前不是该组织成员）、`not_unassigned`（成员已经属于正式计费组）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ResolveBillingGroupsResponse> ResolveBillingGroupsAsync(
            string organizationId,

            global::Qoder.Admin.ResolveBillingGroupsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量处理 Unassigned 成员<br/>
        /// 将 `Unassigned` 中的成员批量移至一个正式计费组。适用版本：Enterprise。<br/>
        /// - 与单成员分配接口不同，该接口不会重新分配已经属于其他正式计费组的成员，并会返回部分成功明细，而不是因单个成员失败而终止整个批次。<br/>
        /// - `userIds` 单次包含 1–100 个用户 ID，且不应包含重复值。<br/>
        /// - `billingGroupId` 必须指向正式计费组，不能为 `unassigned`。<br/>
        /// - 失败原因：`not_found`（用户不存在）、`not_in_org`（用户当前不是该组织成员）、`not_unassigned`（成员已经属于正式计费组）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ResolveBillingGroupsResponse>> ResolveBillingGroupsAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.ResolveBillingGroupsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量处理 Unassigned 成员<br/>
        /// 将 `Unassigned` 中的成员批量移至一个正式计费组。适用版本：Enterprise。<br/>
        /// - 与单成员分配接口不同，该接口不会重新分配已经属于其他正式计费组的成员，并会返回部分成功明细，而不是因单个成员失败而终止整个批次。<br/>
        /// - `userIds` 单次包含 1–100 个用户 ID，且不应包含重复值。<br/>
        /// - `billingGroupId` 必须指向正式计费组，不能为 `unassigned`。<br/>
        /// - 失败原因：`not_found`（用户不存在）、`not_in_org`（用户当前不是该组织成员）、`not_unassigned`（成员已经属于正式计费组）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userIds">
        /// 要从 `Unassigned` 移出的用户 ID，1–100 个，不应包含重复值。
        /// </param>
        /// <param name="billingGroupId">
        /// 目标正式计费组 ID，不能为 `unassigned`。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ResolveBillingGroupsResponse> ResolveBillingGroupsAsync(
            string organizationId,
            global::System.Collections.Generic.IList<string> userIds,
            string billingGroupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}