#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 列出文件扩展名<br/>
        /// 列出组织中有 AI 代码活动的文件扩展名统计（按文件类型统计 AI 代码指标）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListAiCodeFileExtensionsResponse> ListAiCodeFileExtensionsAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出文件扩展名<br/>
        /// 列出组织中有 AI 代码活动的文件扩展名统计（按文件类型统计 AI 代码指标）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListAiCodeFileExtensionsResponse>> ListAiCodeFileExtensionsAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}