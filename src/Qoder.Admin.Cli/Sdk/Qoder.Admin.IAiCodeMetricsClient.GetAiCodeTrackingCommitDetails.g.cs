#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 获取提交 AI 归因详情<br/>
        /// 批量获取提交级别的 AI 代码归因详情，包含文件级的行范围注解。<br/>
        /// - `commitHashes` 必填，最多 50 个；响应中的 `data.commits` 保持请求顺序。<br/>
        /// - 400 `BadRequest` 常见原因：`commitHashes` 为空或超过 50。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetAiCodeTrackingCommitDetailsResponse> GetAiCodeTrackingCommitDetailsAsync(
            string organizationId,

            global::Qoder.Admin.GetAiCodeTrackingCommitDetailsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取提交 AI 归因详情<br/>
        /// 批量获取提交级别的 AI 代码归因详情，包含文件级的行范围注解。<br/>
        /// - `commitHashes` 必填，最多 50 个；响应中的 `data.commits` 保持请求顺序。<br/>
        /// - 400 `BadRequest` 常见原因：`commitHashes` 为空或超过 50。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetAiCodeTrackingCommitDetailsResponse>> GetAiCodeTrackingCommitDetailsAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.GetAiCodeTrackingCommitDetailsRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取提交 AI 归因详情<br/>
        /// 批量获取提交级别的 AI 代码归因详情，包含文件级的行范围注解。<br/>
        /// - `commitHashes` 必填，最多 50 个；响应中的 `data.commits` 保持请求顺序。<br/>
        /// - 400 `BadRequest` 常见原因：`commitHashes` 为空或超过 50。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="commitHashes">
        /// 提交哈希列表，最多 50 个。
        /// </param>
        /// <param name="branch">
        /// 分支名称（用于限定查询范围）。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetAiCodeTrackingCommitDetailsResponse> GetAiCodeTrackingCommitDetailsAsync(
            string organizationId,
            global::System.Collections.Generic.IList<string> commitHashes,
            string? branch = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}