#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 获取 AI 代码每日趋势<br/>
        /// 获取 AI 代码的每日趋势数据，包含三组数据：AI 代码占比趋势（`items`）、Agent 代码按语言分布趋势（`extItems`）、Tab 补全接受率趋势（`nextItems`）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse> GetAiCodeStatsDailyTrendAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取 AI 代码每日趋势<br/>
        /// 获取 AI 代码的每日趋势数据，包含三组数据：AI 代码占比趋势（`items`）、Agent 代码按语言分布趋势（`extItems`）、Tab 补全接受率趋势（`nextItems`）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeStatsDailyTrendResponse>> GetAiCodeStatsDailyTrendAsResponseAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}