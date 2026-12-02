#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取企业的 AI 使用数据<br/>
        /// 获取指定时间范围内，企业整体的 AI 使用数据汇总（`metrics`）与逐日数据（`daily_trend`）。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `use_git_ai` 控制代码贡献数据（`ai_commit_lines`、`non_ai_commit_lines`、`total_commit_lines`）的统计口径。查询范围内仅含原有口径上报的数据时按原有口径计算；同时包含两种口径时聚合整个查询范围的数据后再计算。<br/>
        /// - 汇总 `metrics` 不含 `total_requests`，该字段仅在 `daily_trend` 中返回。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="timezone">
        /// Default Value: Asia/Shanghai
        /// </param>
        /// <param name="useGitAi">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetEnterpriseAiMetricsResponse> GetEnterpriseAiMetricsAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            bool? useGitAi = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取企业的 AI 使用数据<br/>
        /// 获取指定时间范围内，企业整体的 AI 使用数据汇总（`metrics`）与逐日数据（`daily_trend`）。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `use_git_ai` 控制代码贡献数据（`ai_commit_lines`、`non_ai_commit_lines`、`total_commit_lines`）的统计口径。查询范围内仅含原有口径上报的数据时按原有口径计算；同时包含两种口径时聚合整个查询范围的数据后再计算。<br/>
        /// - 汇总 `metrics` 不含 `total_requests`，该字段仅在 `daily_trend` 中返回。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="timezone">
        /// Default Value: Asia/Shanghai
        /// </param>
        /// <param name="useGitAi">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetEnterpriseAiMetricsResponse>> GetEnterpriseAiMetricsAsResponseAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            bool? useGitAi = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}