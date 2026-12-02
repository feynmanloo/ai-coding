
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 成员数据模块特定筛选条件
    /// </summary>
    public sealed partial class QueryDashboardMemberDataRequestMemberOptions
    {
        /// <summary>
        /// 排序字段（如memberName、lastActiveTime、dialogCount、completionGenerateCount、aiGenerateCodeLines等）<br/>
        /// Example: completionGenerateCount
        /// </summary>
        /// <example>completionGenerateCount</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortBy")]
        public string? SortBy { get; set; }

        /// <summary>
        /// 排序方向<br/>
        /// Example: desc
        /// </summary>
        /// <example>desc</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortOrder")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryDashboardMemberDataRequestMemberOptionsSortOrderJsonConverter))]
        public global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder? SortOrder { get; set; }

        /// <summary>
        /// 搜索成员名称或昵称的关键词<br/>
        /// Example: user1
        /// </summary>
        /// <example>user1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("searchKeyword")]
        public string? SearchKeyword { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequestMemberOptions" /> class.
        /// </summary>
        /// <param name="sortBy">
        /// 排序字段（如memberName、lastActiveTime、dialogCount、completionGenerateCount、aiGenerateCodeLines等）<br/>
        /// Example: completionGenerateCount
        /// </param>
        /// <param name="sortOrder">
        /// 排序方向<br/>
        /// Example: desc
        /// </param>
        /// <param name="searchKeyword">
        /// 搜索成员名称或昵称的关键词<br/>
        /// Example: user1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataRequestMemberOptions(
            string? sortBy,
            global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptionsSortOrder? sortOrder,
            string? searchKeyword)
        {
            this.SortBy = sortBy;
            this.SortOrder = sortOrder;
            this.SearchKeyword = searchKeyword;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequestMemberOptions" /> class.
        /// </summary>
        public QueryDashboardMemberDataRequestMemberOptions()
        {
        }

    }
}