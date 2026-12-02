#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 列出组织席位·月余额批次<br/>
        /// **本接口仅适用于通过三方渠道（如云市场兑换码）购买的组织。**<br/>
        /// 按组织维度分页返回席位·月余额批次明细。响应只包含每个批次的具体信息，不返回汇总。<br/>
        /// 席位·月余额不同于成员统计里的 `remainingSeats`（仅适用于非三方渠道购买的组织，表示已购席位中剩余可用席位数）；席位·月余额表示组织还剩多少可消费的席位·月批次。一个组织可能多次充值，每一笔批次都有独立的剩余数量和到期时间。<br/>
        /// - 分页使用 `pageSize` / `pageToken`：翻页时把响应里的 `nextToken` 原样作为下一次请求的 `pageToken`；`nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 部分批次可能**不返回** `redemptionCodeId`、`sourceChannel`、`thirdPartyInstanceId` 或 `productCode`。<br/>
        /// - 计算当前可用余额：汇总满足 `status == "active" AND effectiveAt &lt;= now AND expiresAt &gt; now AND remainingSeatMonths &gt; 0` 的批次的 `remainingSeatMonths`。过期状态由后台任务异步刷新，可能存在延迟。<br/>
        /// - 400 错误：`status` 非法（`invalid status, must be one of: active, exhausted, expired, refunded`）、`pageToken` 非法（`invalid pageToken`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListSeatMonthBatchesResponse> ListSeatMonthBatchesAsync(
            string organizationId,
            global::Qoder.Admin.ListSeatMonthBatchesStatus? status = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出组织席位·月余额批次<br/>
        /// **本接口仅适用于通过三方渠道（如云市场兑换码）购买的组织。**<br/>
        /// 按组织维度分页返回席位·月余额批次明细。响应只包含每个批次的具体信息，不返回汇总。<br/>
        /// 席位·月余额不同于成员统计里的 `remainingSeats`（仅适用于非三方渠道购买的组织，表示已购席位中剩余可用席位数）；席位·月余额表示组织还剩多少可消费的席位·月批次。一个组织可能多次充值，每一笔批次都有独立的剩余数量和到期时间。<br/>
        /// - 分页使用 `pageSize` / `pageToken`：翻页时把响应里的 `nextToken` 原样作为下一次请求的 `pageToken`；`nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 部分批次可能**不返回** `redemptionCodeId`、`sourceChannel`、`thirdPartyInstanceId` 或 `productCode`。<br/>
        /// - 计算当前可用余额：汇总满足 `status == "active" AND effectiveAt &lt;= now AND expiresAt &gt; now AND remainingSeatMonths &gt; 0` 的批次的 `remainingSeatMonths`。过期状态由后台任务异步刷新，可能存在延迟。<br/>
        /// - 400 错误：`status` 非法（`invalid status, must be one of: active, exhausted, expired, refunded`）、`pageToken` 非法（`invalid pageToken`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListSeatMonthBatchesResponse>> ListSeatMonthBatchesAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.ListSeatMonthBatchesStatus? status = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}