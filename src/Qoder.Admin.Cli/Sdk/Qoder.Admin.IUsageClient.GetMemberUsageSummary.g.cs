#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 获取用量汇总<br/>
        /// 按指定维度汇总成员在给定时间范围内的 Credits 消耗。时间范围不得超过 7 天。<br/>
        /// 常见 400 错误：缺少必填参数（如 `startDate is required`）、时间范围超限（`date range must not exceed 7 days`）、`groupBy` 无效（`groupBy is required and must be 'source' or 'operation'`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="groupBy"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetMemberUsageSummaryResponse> GetMemberUsageSummaryAsync(
            string organizationId,
            string memberId,
            string startDate,
            string endDate,
            global::Qoder.Admin.GetMemberUsageSummaryGroupBy groupBy,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取用量汇总<br/>
        /// 按指定维度汇总成员在给定时间范围内的 Credits 消耗。时间范围不得超过 7 天。<br/>
        /// 常见 400 错误：缺少必填参数（如 `startDate is required`）、时间范围超限（`date range must not exceed 7 days`）、`groupBy` 无效（`groupBy is required and must be 'source' or 'operation'`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="groupBy"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetMemberUsageSummaryResponse>> GetMemberUsageSummaryAsResponseAsync(
            string organizationId,
            string memberId,
            string startDate,
            string endDate,
            global::Qoder.Admin.GetMemberUsageSummaryGroupBy groupBy,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}