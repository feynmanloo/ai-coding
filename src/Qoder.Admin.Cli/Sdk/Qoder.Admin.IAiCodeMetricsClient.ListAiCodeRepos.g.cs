#nullable enable

namespace Qoder.Admin
{
    public partial interface IAiCodeMetricsClient
    {
        /// <summary>
        /// 列出仓库<br/>
        /// 列出组织中有 AI 代码活动的仓库。<br/>
        /// 本接口使用页码分页（`page` + `per_page`），响应包含 `totalCount`，不同于通用的游标分页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="query"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="perPage">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListAiCodeReposResponse> ListAiCodeReposAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? query = default,
            int? page = default,
            int? perPage = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出仓库<br/>
        /// 列出组织中有 AI 代码活动的仓库。<br/>
        /// 本接口使用页码分页（`page` + `per_page`），响应包含 `totalCount`，不同于通用的游标分页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="query"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="perPage">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListAiCodeReposResponse>> ListAiCodeReposAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? query = default,
            int? page = default,
            int? perPage = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}