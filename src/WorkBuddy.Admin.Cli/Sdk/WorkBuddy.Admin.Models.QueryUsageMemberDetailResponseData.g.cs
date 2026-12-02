
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMemberDetailResponseData
    {
        /// <summary>
        /// 用量明细列表，按事件逐条返回
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItem>? Items { get; set; }

        /// <summary>
        /// V1：符合筛选条件的总记录数；V2：仅为当前页返回条数（不代表总量）<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// V1：当前页码；V2：固定回显，无业务含义<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 【V2 专用】下一页游标，为空字符串表示无更多数据。仅 version=2 时返回<br/>
        /// Example: eyJvZmZzZXQiOjEwMH0=
        /// </summary>
        /// <example>eyJvZmZzZXQiOjEwMH0=</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextPageToken")]
        public string? NextPageToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 用量明细列表，按事件逐条返回
        /// </param>
        /// <param name="totalCount">
        /// V1：符合筛选条件的总记录数；V2：仅为当前页返回条数（不代表总量）<br/>
        /// Example: 100
        /// </param>
        /// <param name="pageNum">
        /// V1：当前页码；V2：固定回显，无业务含义<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小<br/>
        /// Example: 100
        /// </param>
        /// <param name="nextPageToken">
        /// 【V2 专用】下一页游标，为空字符串表示无更多数据。仅 version=2 时返回<br/>
        /// Example: eyJvZmZzZXQiOjEwMH0=
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberDetailResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItem>? items,
            int? totalCount,
            int? pageNum,
            int? pageSize,
            string? nextPageToken)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.NextPageToken = nextPageToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseData" /> class.
        /// </summary>
        public QueryUsageMemberDetailResponseData()
        {
        }

    }
}