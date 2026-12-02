#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询指定周期席位·月消耗<br/>
        /// **本接口仅适用于通过三方渠道（如云市场兑换码）购买的组织。** 返回的是云市场需要认账/上报的实际净消耗，不是组织内部所有席位·月流水（测试、赠送等非云市场购买、不需要上报的记录不会出现在响应中）。<br/>
        /// 按组织维度分页返回指定周期范围内的成员席位·月消耗。响应按成员和计费周期聚合，不返回席位·月批次明细。<br/>
        /// - 计算口径：`netSeatMonths = max(consumedSeatMonths - refundedSeatMonths, 0)`。全额返还后 `netSeatMonths` 可能为 0。<br/>
        /// - 返还扣减：成员在当前周期被移除且该周期未使用任何 Credits 时，席位·月返还给组织；满足同一组织、可关联原席位分配 ID、带原周期起止时间、返还流水为 `REFUND` / `INCREASE` 的返还会从该周期消耗中扣除。<br/>
        /// - 查询结果只包含满足 `periodStart &gt;= 请求 periodStart` 且 `periodEnd &lt;= 请求 periodEnd` 的完整计费周期，建议使用实际计费周期边界查询。<br/>
        /// - 历史边界：接口上线时间为 2026-06-24T16:00:00Z，上线前的数据无法保证完整性。<br/>
        /// - 排序：按 `periodStart` 倒序、`memberId` 升序、`userId` 升序。分页使用 `pageSize` / `pageToken`，`pageToken` 取响应里的 `nextToken`；未返回 `nextToken` 表示没有下一页。<br/>
        /// - 400 错误：缺少 `periodStart` / `periodEnd`、时间格式非法（须 RFC3339）、`periodStart` 不早于 `periodEnd`、`pageToken` 非法。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="memberId"></param>
        /// <param name="userId"></param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListSeatMonthUsagesResponse> ListSeatMonthUsagesAsync(
            string organizationId,
            global::System.DateTime periodStart,
            global::System.DateTime periodEnd,
            string? memberId = default,
            string? userId = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指定周期席位·月消耗<br/>
        /// **本接口仅适用于通过三方渠道（如云市场兑换码）购买的组织。** 返回的是云市场需要认账/上报的实际净消耗，不是组织内部所有席位·月流水（测试、赠送等非云市场购买、不需要上报的记录不会出现在响应中）。<br/>
        /// 按组织维度分页返回指定周期范围内的成员席位·月消耗。响应按成员和计费周期聚合，不返回席位·月批次明细。<br/>
        /// - 计算口径：`netSeatMonths = max(consumedSeatMonths - refundedSeatMonths, 0)`。全额返还后 `netSeatMonths` 可能为 0。<br/>
        /// - 返还扣减：成员在当前周期被移除且该周期未使用任何 Credits 时，席位·月返还给组织；满足同一组织、可关联原席位分配 ID、带原周期起止时间、返还流水为 `REFUND` / `INCREASE` 的返还会从该周期消耗中扣除。<br/>
        /// - 查询结果只包含满足 `periodStart &gt;= 请求 periodStart` 且 `periodEnd &lt;= 请求 periodEnd` 的完整计费周期，建议使用实际计费周期边界查询。<br/>
        /// - 历史边界：接口上线时间为 2026-06-24T16:00:00Z，上线前的数据无法保证完整性。<br/>
        /// - 排序：按 `periodStart` 倒序、`memberId` 升序、`userId` 升序。分页使用 `pageSize` / `pageToken`，`pageToken` 取响应里的 `nextToken`；未返回 `nextToken` 表示没有下一页。<br/>
        /// - 400 错误：缺少 `periodStart` / `periodEnd`、时间格式非法（须 RFC3339）、`periodStart` 不早于 `periodEnd`、`pageToken` 非法。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="memberId"></param>
        /// <param name="userId"></param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListSeatMonthUsagesResponse>> ListSeatMonthUsagesAsResponseAsync(
            string organizationId,
            global::System.DateTime periodStart,
            global::System.DateTime periodEnd,
            string? memberId = default,
            string? userId = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}