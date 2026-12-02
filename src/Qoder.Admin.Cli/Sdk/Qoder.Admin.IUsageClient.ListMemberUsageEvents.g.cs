#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 列出用量事件<br/>
        /// 分页获取指定成员的聚合 Credits 用量记录。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。<br/>
        /// - `finishAt` 会随同一事件的新用量上报而更新；`eventId` 和 `beginAt` 保持不变。<br/>
        /// - 本统计 API 中的 `Lite` / `lite` 仅用于查询或表示历史用量，不代表当前可选模型档位。<br/>
        /// - 常见 400 原因：日期格式错误、时间范围超过 7 天、`sessionId` 重复指定。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListMemberUsageEventsResponse> ListMemberUsageEventsAsync(
            string organizationId,
            string memberId,
            string? startDate = default,
            string? endDate = default,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出用量事件<br/>
        /// 分页获取指定成员的聚合 Credits 用量记录。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。<br/>
        /// - `finishAt` 会随同一事件的新用量上报而更新；`eventId` 和 `beginAt` 保持不变。<br/>
        /// - 本统计 API 中的 `Lite` / `lite` 仅用于查询或表示历史用量，不代表当前可选模型档位。<br/>
        /// - 常见 400 原因：日期格式错误、时间范围超过 7 天、`sessionId` 重复指定。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListMemberUsageEventsResponse>> ListMemberUsageEventsAsResponseAsync(
            string organizationId,
            string memberId,
            string? startDate = default,
            string? endDate = default,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}