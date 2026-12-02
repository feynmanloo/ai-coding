
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `repo_urls` 与 `repo_names` 不能同时传入；均未传入时返回企业下所有仓库的数据。<br/>
    /// Example: {"start_date":"2026-08-01","end_date":"2026-08-07","repo_urls":["https://git.example.com/org/trae-server"],"sort_by":"ai_contribution_rate","order":"desc","page":1,"page_size":100}
    /// </summary>
    public sealed partial class GetRepositoryAiContributionRequest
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
        /// 仓库 URL 列表，用于筛选指定仓库，最多 100 个，不能与 `repo_names` 同时传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_urls")]
        public global::System.Collections.Generic.IList<string>? RepoUrls { get; set; }

        /// <summary>
        /// 仓库名称列表，用于筛选指定仓库，最多 100 个，不能与 `repo_urls` 同时传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_names")]
        public global::System.Collections.Generic.IList<string>? RepoNames { get; set; }

        /// <summary>
        /// 排序字段。<br/>
        /// Default Value: ai_contribution_rate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sort_by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestSortByJsonConverter))]
        public global::Trae.Admin.GetRepositoryAiContributionRequestSortBy? SortBy { get; set; }

        /// <summary>
        /// 排序方向。<br/>
        /// Default Value: desc
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.GetRepositoryAiContributionRequestOrderJsonConverter))]
        public global::Trae.Admin.GetRepositoryAiContributionRequestOrder? Order { get; set; }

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
        /// Initializes a new instance of the <see cref="GetRepositoryAiContributionRequest" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRepositoryAiContributionRequest(
            string startDate,
            string endDate,
            string? timezone,
            global::System.Collections.Generic.IList<string>? repoUrls,
            global::System.Collections.Generic.IList<string>? repoNames,
            global::Trae.Admin.GetRepositoryAiContributionRequestSortBy? sortBy,
            global::Trae.Admin.GetRepositoryAiContributionRequestOrder? order,
            int? page,
            int? pageSize)
        {
            this.StartDate = startDate ?? throw new global::System.ArgumentNullException(nameof(startDate));
            this.EndDate = endDate ?? throw new global::System.ArgumentNullException(nameof(endDate));
            this.Timezone = timezone;
            this.RepoUrls = repoUrls;
            this.RepoNames = repoNames;
            this.SortBy = sortBy;
            this.Order = order;
            this.Page = page;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRepositoryAiContributionRequest" /> class.
        /// </summary>
        public GetRepositoryAiContributionRequest()
        {
        }

    }
}