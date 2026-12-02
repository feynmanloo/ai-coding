#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 获取 AI 代码统计概览<br/>
        /// 获取组织 AI 代码的整体统计数据（提交代码中 AI 贡献的总量和占比）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 本统计 API 中的 `Lite` / `lite` 仅用于查询或表示历史用量，不代表当前可选模型档位。<br/>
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
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AiCodeStatsOverview> GetAiCodeStatsOverviewAsync(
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
        /// 获取 AI 代码统计概览<br/>
        /// 获取组织 AI 代码的整体统计数据（提交代码中 AI 贡献的总量和占比）。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 本统计 API 中的 `Lite` / `lite` 仅用于查询或表示历史用量，不代表当前可选模型档位。<br/>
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
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.AiCodeStatsOverview>> GetAiCodeStatsOverviewAsResponseAsync(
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