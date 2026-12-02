
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardMemberDataResponseData
    {
        /// <summary>
        /// 成员数据列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataMember>? Members { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataPagination? Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseData" /> class.
        /// </summary>
        /// <param name="members">
        /// 成员数据列表
        /// </param>
        /// <param name="pagination">
        /// 分页信息
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataMember>? members,
            global::WorkBuddy.Admin.QueryDashboardMemberDataResponseDataPagination? pagination)
        {
            this.Members = members;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseData" /> class.
        /// </summary>
        public QueryDashboardMemberDataResponseData()
        {
        }

    }
}