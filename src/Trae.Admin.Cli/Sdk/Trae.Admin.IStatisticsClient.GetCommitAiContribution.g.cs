#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 按 Commit 获取 AI 贡献率<br/>
        /// 按提交记录维度获取指定时间范围内的 AI 代码贡献数据，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 未传入时查询企业下所有仓库。<br/>
        /// - `abnormal_commit` 表示该提交是否命中「异常 Commit 排除规则」。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// - 原文响应示例 JSON 缺少逗号，此处示例已修正。<br/>
        /// 所需权限：`statistics`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetCommitAiContributionResponse> GetCommitAiContributionAsync(

            global::Trae.Admin.GetCommitAiContributionRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按 Commit 获取 AI 贡献率<br/>
        /// 按提交记录维度获取指定时间范围内的 AI 代码贡献数据，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 未传入时查询企业下所有仓库。<br/>
        /// - `abnormal_commit` 表示该提交是否命中「异常 Commit 排除规则」。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// - 原文响应示例 JSON 缺少逗号，此处示例已修正。<br/>
        /// 所需权限：`statistics`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetCommitAiContributionResponse>> GetCommitAiContributionAsResponseAsync(

            global::Trae.Admin.GetCommitAiContributionRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按 Commit 获取 AI 贡献率<br/>
        /// 按提交记录维度获取指定时间范围内的 AI 代码贡献数据，响应为分页格式（分页参数 `page`/`page_size` 位于请求体中）。<br/>
        /// **注意事项**<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释；文档未说明最大时间跨度。<br/>
        /// - `repo_urls` 未传入时查询企业下所有仓库。<br/>
        /// - `abnormal_commit` 表示该提交是否命中「异常 Commit 排除规则」。<br/>
        /// - 文档标注的所需权限为 `statistics`（其他数据分析接口为 `statistics:read`），此处按原文记录。<br/>
        /// - 原文响应示例 JSON 缺少逗号，此处示例已修正。<br/>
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
        /// 仓库 URL 列表，用于筛选指定仓库，最多 100 个。未传入时查询企业下所有仓库。
        /// </param>
        /// <param name="commitIds">
        /// 提交 ID 列表，用于筛选指定提交记录。
        /// </param>
        /// <param name="authorEmails">
        /// 提交者邮箱列表，用于筛选指定提交者，最多 100 个。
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
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetCommitAiContributionResponse> GetCommitAiContributionAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            global::System.Collections.Generic.IList<string>? repoUrls = default,
            global::System.Collections.Generic.IList<string>? commitIds = default,
            global::System.Collections.Generic.IList<string>? authorEmails = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}