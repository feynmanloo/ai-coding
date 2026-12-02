#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 获取成员 AI 代码排名<br/>
        /// 获取组织成员按 AI 代码贡献量的排名。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 额外支持 `limit` 控制返回的最大成员数（默认 10）。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetAiCodeMemberRankingResponse> GetAiCodeMemberRankingAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            int? limit = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员 AI 代码排名<br/>
        /// 获取组织成员按 AI 代码贡献量的排名。<br/>
        /// - `start_date` 和 `end_date` 均为必填，且时间范围不超过 90 天。<br/>
        /// - 额外支持 `limit` 控制返回的最大成员数（默认 10）。<br/>
        /// - 400 `BadRequest` 常见原因：`start_date` / `end_date` 缺失、时间范围超过 90 天。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="repoName"></param>
        /// <param name="primaryBranchOnly"></param>
        /// <param name="userId"></param>
        /// <param name="fileExtensions"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeMemberRankingResponse>> GetAiCodeMemberRankingAsResponseAsync(
            string organizationId,
            string startDate,
            string endDate,
            string? repoName = default,
            string? primaryBranchOnly = default,
            string? userId = default,
            string? fileExtensions = default,
            int? limit = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}