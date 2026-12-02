
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 分页信息
    /// </summary>
    public sealed partial class QueryDashboardMemberDataResponseDataPagination
    {
        /// <summary>
        /// 当前页码<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        public int? Page { get; set; }

        /// <summary>
        /// 每页数量<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 总记录数<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public int? Total { get; set; }

        /// <summary>
        /// 总页数<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalPage")]
        public int? TotalPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseDataPagination" /> class.
        /// </summary>
        /// <param name="page">
        /// 当前页码<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页数量<br/>
        /// Example: 10
        /// </param>
        /// <param name="total">
        /// 总记录数<br/>
        /// Example: 3
        /// </param>
        /// <param name="totalPage">
        /// 总页数<br/>
        /// Example: 1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataResponseDataPagination(
            int? page,
            int? pageSize,
            int? total,
            int? totalPage)
        {
            this.Page = page;
            this.PageSize = pageSize;
            this.Total = total;
            this.TotalPage = totalPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseDataPagination" /> class.
        /// </summary>
        public QueryDashboardMemberDataResponseDataPagination()
        {
        }

    }
}