#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 获取计费组用量<br/>
        /// 按计费组、用户和统计期间返回 Credits 用量汇总行。适用版本：Enterprise。<br/>
        /// - 行的唯一维度为 `(billingGroupId, userId, periodStart, periodEnd)`。如果一个成员在同一期间内先后在两个计费组中消耗 Credits，该用户会返回两行。<br/>
        /// - Credits 消耗时会固定其归属，因此成员重新分配或计费组删除后，历史用量行不会移动。<br/>
        /// - 建议使用列出用量统计期间接口返回的 `periodEnd`；如果时间戳不能精确匹配已知统计期间，响应可能为空。<br/>
        /// - 查询已删除计费组时，可将其保留的 ID 作为 `billingGroupId` 传入。已删除计费组不会出现在列出计费组响应中，请从不带计费组过滤的用量响应中枚举其 ID。<br/>
        /// - 汇总时应使用 `billingGroupId` 而不是名称，因为计费组改名也会改变历史用量行解析出的名称。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="periodEnd"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetBillingGroupUsageResponse> GetBillingGroupUsageAsync(
            string organizationId,
            string? billingGroupId = default,
            global::System.DateTime? periodEnd = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取计费组用量<br/>
        /// 按计费组、用户和统计期间返回 Credits 用量汇总行。适用版本：Enterprise。<br/>
        /// - 行的唯一维度为 `(billingGroupId, userId, periodStart, periodEnd)`。如果一个成员在同一期间内先后在两个计费组中消耗 Credits，该用户会返回两行。<br/>
        /// - Credits 消耗时会固定其归属，因此成员重新分配或计费组删除后，历史用量行不会移动。<br/>
        /// - 建议使用列出用量统计期间接口返回的 `periodEnd`；如果时间戳不能精确匹配已知统计期间，响应可能为空。<br/>
        /// - 查询已删除计费组时，可将其保留的 ID 作为 `billingGroupId` 传入。已删除计费组不会出现在列出计费组响应中，请从不带计费组过滤的用量响应中枚举其 ID。<br/>
        /// - 汇总时应使用 `billingGroupId` 而不是名称，因为计费组改名也会改变历史用量行解析出的名称。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="periodEnd"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetBillingGroupUsageResponse>> GetBillingGroupUsageAsResponseAsync(
            string organizationId,
            string? billingGroupId = default,
            global::System.DateTime? periodEnd = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}