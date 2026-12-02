#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 列出计费组成员<br/>
        /// 列出计费组的当前成员。适用版本：Enterprise。<br/>
        /// - 将 `billing_group_id` 设为 `unassigned`，可列出未明确分配计费组的成员。<br/>
        /// - `email` 不可用时省略，最后一页省略 `nextToken`。<br/>
        /// - 没有当前成员的计费组 ID（包括未知 ID）会返回 `200 OK` 和空 `members` 数组；本接口不会因未知 ID 返回 `NotFound`，如需判断资源是否存在请使用操作类接口。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListBillingGroupMembersResponse> ListBillingGroupMembersAsync(
            string organizationId,
            string billingGroupId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出计费组成员<br/>
        /// 列出计费组的当前成员。适用版本：Enterprise。<br/>
        /// - 将 `billing_group_id` 设为 `unassigned`，可列出未明确分配计费组的成员。<br/>
        /// - `email` 不可用时省略，最后一页省略 `nextToken`。<br/>
        /// - 没有当前成员的计费组 ID（包括未知 ID）会返回 `200 OK` 和空 `members` 数组；本接口不会因未知 ID 返回 `NotFound`，如需判断资源是否存在请使用操作类接口。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListBillingGroupMembersResponse>> ListBillingGroupMembersAsResponseAsync(
            string organizationId,
            string billingGroupId,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}