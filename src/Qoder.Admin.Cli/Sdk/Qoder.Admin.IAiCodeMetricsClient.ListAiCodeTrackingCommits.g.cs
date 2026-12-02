#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 列出 Commit 明细<br/>
        /// 逐条列出提交级 AI 代码统计数据，按提交时间倒序排列。每条记录包含「产品 x 场景」的交叉拆解（12 对 `linesAdded / linesDeleted` 列）。<br/>
        /// - 使用**偏移量分页**（`page` + `pageSize`），响应包含 `totalItems` / `totalPages`。<br/>
        /// - `userId` 和 `userEmail` 同时提供时，`userId` 优先。<br/>
        /// - 需组织已开通 **AI 代码数据分析** 能力，否则可能返回 403。<br/>
        /// - 400 `BadRequest` 常见原因：`organization_id` / `userId` 不是合法 UUID。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="userId"></param>
        /// <param name="userEmail"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="repoName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListAiCodeTrackingCommitsResponse> ListAiCodeTrackingCommitsAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            int? page = default,
            int? pageSize = default,
            string? repoName = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出 Commit 明细<br/>
        /// 逐条列出提交级 AI 代码统计数据，按提交时间倒序排列。每条记录包含「产品 x 场景」的交叉拆解（12 对 `linesAdded / linesDeleted` 列）。<br/>
        /// - 使用**偏移量分页**（`page` + `pageSize`），响应包含 `totalItems` / `totalPages`。<br/>
        /// - `userId` 和 `userEmail` 同时提供时，`userId` 优先。<br/>
        /// - 需组织已开通 **AI 代码数据分析** 能力，否则可能返回 403。<br/>
        /// - 400 `BadRequest` 常见原因：`organization_id` / `userId` 不是合法 UUID。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="userId"></param>
        /// <param name="userEmail"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="repoName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListAiCodeTrackingCommitsResponse>> ListAiCodeTrackingCommitsAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            int? page = default,
            int? pageSize = default,
            string? repoName = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}