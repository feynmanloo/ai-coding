
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Example: {"start_date":"2026-08-01","end_date":"2026-08-07","repo_urls":["https://git.example.com/org/trae-server"],"commit_ids":["a1b2c3d4e5f60789xxxxxx1234567890abcdef12"],"author_emails":["name@example.com"],"page":1,"page_size":100}
    /// </summary>
    public sealed partial class GetCommitAiContributionRequest
    {
        /// <summary>
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </summary>
        /// <example>2026-08-01</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_date")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StartDate { get; set; }

        /// <summary>
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-07
        /// </summary>
        /// <example>2026-08-07</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_date")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndDate { get; set; }

        /// <summary>
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </summary>
        /// <example>Asia/Shanghai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// 仓库 URL 列表，用于筛选指定仓库，最多 100 个。未传入时查询企业下所有仓库。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_urls")]
        public global::System.Collections.Generic.IList<string>? RepoUrls { get; set; }

        /// <summary>
        /// 提交 ID 列表，用于筛选指定提交记录。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commit_ids")]
        public global::System.Collections.Generic.IList<string>? CommitIds { get; set; }

        /// <summary>
        /// 提交者邮箱列表，用于筛选指定提交者，最多 100 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("author_emails")]
        public global::System.Collections.Generic.IList<string>? AuthorEmails { get; set; }

        /// <summary>
        /// 页码，从 1 开始。<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        public int? Page { get; set; }

        /// <summary>
        /// 每页数量，最大为 500。<br/>
        /// Default Value: 100
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int? PageSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCommitAiContributionRequest" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetCommitAiContributionRequest(
            string startDate,
            string endDate,
            string? timezone,
            global::System.Collections.Generic.IList<string>? repoUrls,
            global::System.Collections.Generic.IList<string>? commitIds,
            global::System.Collections.Generic.IList<string>? authorEmails,
            int? page,
            int? pageSize)
        {
            this.StartDate = startDate ?? throw new global::System.ArgumentNullException(nameof(startDate));
            this.EndDate = endDate ?? throw new global::System.ArgumentNullException(nameof(endDate));
            this.Timezone = timezone;
            this.RepoUrls = repoUrls;
            this.CommitIds = commitIds;
            this.AuthorEmails = authorEmails;
            this.Page = page;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCommitAiContributionRequest" /> class.
        /// </summary>
        public GetCommitAiContributionRequest()
        {
        }

    }
}