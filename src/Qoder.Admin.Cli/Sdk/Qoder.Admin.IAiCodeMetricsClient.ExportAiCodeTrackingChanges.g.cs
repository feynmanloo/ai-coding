#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 导出 Change CSV<br/>
        /// 以流式 CSV 格式导出 change 数据。导出过程由服务端自动完成分页聚合，**调用方无需自行翻页**（因此不接受 `page` / `pageSize`）。<br/>
        /// - CSV 导出为扁平格式，不包含 `metadata`（文件级明细）。<br/>
        /// - `userId` 和 `userEmail` 同时提供时，`userId` 优先。<br/>
        /// - 需组织已开通 **AI 代码数据分析** 能力，否则可能返回 403。<br/>
        /// - 400 `BadRequest` 常见原因：`organization_id` / `userId` 不是合法 UUID。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="userId"></param>
        /// <param name="userEmail"></param>
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ExportAiCodeTrackingChangesAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            global::Qoder.Admin.AiCodeSource? source = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 导出 Change CSV<br/>
        /// 以流式 CSV 格式导出 change 数据。导出过程由服务端自动完成分页聚合，**调用方无需自行翻页**（因此不接受 `page` / `pageSize`）。<br/>
        /// - CSV 导出为扁平格式，不包含 `metadata`（文件级明细）。<br/>
        /// - `userId` 和 `userEmail` 同时提供时，`userId` 优先。<br/>
        /// - 需组织已开通 **AI 代码数据分析** 能力，否则可能返回 403。<br/>
        /// - 400 `BadRequest` 常见原因：`organization_id` / `userId` 不是合法 UUID。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="userId"></param>
        /// <param name="userEmail"></param>
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<string>> ExportAiCodeTrackingChangesAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? userId = default,
            string? userEmail = default,
            global::Qoder.Admin.AiCodeSource? source = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}