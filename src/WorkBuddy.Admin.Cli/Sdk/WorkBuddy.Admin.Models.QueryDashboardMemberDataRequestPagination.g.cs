
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 分页参数
    /// </summary>
    public sealed partial class QueryDashboardMemberDataRequestPagination
    {
        /// <summary>
        /// 页码（从1开始）<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Page { get; set; }

        /// <summary>
        /// 每页数量<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PageSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequestPagination" /> class.
        /// </summary>
        /// <param name="page">
        /// 页码（从1开始）<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页数量<br/>
        /// Example: 20
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataRequestPagination(
            int page,
            int pageSize)
        {
            this.Page = page;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequestPagination" /> class.
        /// </summary>
        public QueryDashboardMemberDataRequestPagination()
        {
        }

    }
}