#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 列出计费组<br/>
        /// 列出组织的计费组及其在选中统计期间的 Credits 用量。适用版本：Enterprise。<br/>
        /// - 第一页会在正式计费组前添加系统生成的 `Unassigned` 行（ID 固定为 `unassigned`）。该行不计入 `maxResults`，因此第一页最多可返回 `maxResults + 1` 条。<br/>
        /// - 传入 `keyword` 时，只有关键字匹配 `Unassigned` 名称或其当前成员时才返回该行。<br/>
        /// - `selectedPeriod` 表示各计费组的 `currentUsed` 和 `isBlocked` 所对应的统计期间；无可用期间时省略。<br/>
        /// - `limitAmount` 是计费组的当前配置，并非历史快照。选择历史期间时，`isBlocked` 会将当前上限与所选历史期间的用量比较。<br/>
        /// - 最后一页省略 `nextToken`，调用方应将其视为不透明值。<br/>
        /// - 已删除计费组不会出现在本接口响应中。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodEnd"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListBillingGroupsResponse> ListBillingGroupsAsync(
            string organizationId,
            global::System.DateTime? periodEnd = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出计费组<br/>
        /// 列出组织的计费组及其在选中统计期间的 Credits 用量。适用版本：Enterprise。<br/>
        /// - 第一页会在正式计费组前添加系统生成的 `Unassigned` 行（ID 固定为 `unassigned`）。该行不计入 `maxResults`，因此第一页最多可返回 `maxResults + 1` 条。<br/>
        /// - 传入 `keyword` 时，只有关键字匹配 `Unassigned` 名称或其当前成员时才返回该行。<br/>
        /// - `selectedPeriod` 表示各计费组的 `currentUsed` 和 `isBlocked` 所对应的统计期间；无可用期间时省略。<br/>
        /// - `limitAmount` 是计费组的当前配置，并非历史快照。选择历史期间时，`isBlocked` 会将当前上限与所选历史期间的用量比较。<br/>
        /// - 最后一页省略 `nextToken`，调用方应将其视为不透明值。<br/>
        /// - 已删除计费组不会出现在本接口响应中。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodEnd"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListBillingGroupsResponse>> ListBillingGroupsAsResponseAsync(
            string organizationId,
            global::System.DateTime? periodEnd = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}