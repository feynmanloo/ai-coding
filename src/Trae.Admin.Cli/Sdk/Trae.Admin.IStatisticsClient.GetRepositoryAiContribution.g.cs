#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 按仓库获取 AI 贡献率<br/>
        /// 按仓库维度获取指定时间范围内的 AI 代码贡献数据，支持排序，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 与 `repo_names` 不能同时传入；均未传入时返回企业下所有仓库的数据。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// 所需权限：`statistics`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetRepositoryAiContributionResponse> GetRepositoryAiContributionAsync(

            global::Trae.Admin.GetRepositoryAiContributionRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按仓库获取 AI 贡献率<br/>
        /// 按仓库维度获取指定时间范围内的 AI 代码贡献数据，支持排序，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 与 `repo_names` 不能同时传入；均未传入时返回企业下所有仓库的数据。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// 所需权限：`statistics`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetRepositoryAiContributionResponse>> GetRepositoryAiContributionAsResponseAsync(

            global::Trae.Admin.GetRepositoryAiContributionRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按仓库获取 AI 贡献率<br/>
        /// 按仓库维度获取指定时间范围内的 AI 代码贡献数据，支持排序，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 与 `repo_names` 不能同时传入；均未传入时返回企业下所有仓库的数据。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// 所需权限：`statistics`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-07
        /// </param>
        /// <param name="timezone">
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </param>
        /// <param name="repoUrls">
        /// 仓库 URL 列表，用于筛选指定仓库，最多 100 个，不能与 `repo_names` 同时传入。
        /// </param>
        /// <param name="repoNames">
        /// 仓库名称列表，用于筛选指定仓库，最多 100 个，不能与 `repo_urls` 同时传入。
        /// </param>
        /// <param name="sortBy">
        /// 排序字段。<br/>
        /// Default Value: ai_contribution_rate
        /// </param>
        /// <param name="order">
        /// 排序方向。<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="page">
        /// 页码，从 1 开始。<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页数量，最大为 500。<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetRepositoryAiContributionResponse> GetRepositoryAiContributionAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            global::System.Collections.Generic.IList<string>? repoUrls = default,
            global::System.Collections.Generic.IList<string>? repoNames = default,
            global::Trae.Admin.GetRepositoryAiContributionRequestSortBy? sortBy = default,
            global::Trae.Admin.GetRepositoryAiContributionRequestOrder? order = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}