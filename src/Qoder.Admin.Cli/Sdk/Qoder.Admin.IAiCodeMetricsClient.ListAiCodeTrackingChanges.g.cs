#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 列出 Change 明细<br/>
        /// 逐条列出 IDE 内 AI 代码编辑事件（仅 `action=suggested` 的记录），按事件时间倒序排列。<br/>
        /// - Change 是尚未 git commit 的 IDE 内事件，因此**不支持** `repoName` 过滤，也不具有 `repoName` / `branchName` 维度。<br/>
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
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListAiCodeTrackingChangesResponse> ListAiCodeTrackingChangesAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            int? page = default,
            int? pageSize = default,
            global::Qoder.Admin.AiCodeSource? source = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出 Change 明细<br/>
        /// 逐条列出 IDE 内 AI 代码编辑事件（仅 `action=suggested` 的记录），按事件时间倒序排列。<br/>
        /// - Change 是尚未 git commit 的 IDE 内事件，因此**不支持** `repoName` 过滤，也不具有 `repoName` / `branchName` 维度。<br/>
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
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListAiCodeTrackingChangesResponse>> ListAiCodeTrackingChangesAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            int? page = default,
            int? pageSize = default,
            global::Qoder.Admin.AiCodeSource? source = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}