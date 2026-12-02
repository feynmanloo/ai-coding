
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QuerySessionLogsRequest
    {
        /// <summary>
        /// 查询时间范围（可整体省略）。省略时按 [开启采集时间, 当前时间] 合成。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        public global::WorkBuddy.Admin.QuerySessionLogsRequestTimeRange? TimeRange { get; set; }

        /// <summary>
        /// 筛选条件（可整体省略）。任一字段缺省或传空数组均视为不按该维度筛选。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public global::WorkBuddy.Admin.QuerySessionLogsRequestFilter? Filter { get; set; }

        /// <summary>
        /// 排序规则，格式 `字段:方向`，多字段以逗号分隔。允许字段：startTime、userName；允许方向：asc、desc。默认 startTime:desc<br/>
        /// Example: startTime:desc
        /// </summary>
        /// <example>startTime:desc</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("orderBy")]
        public string? OrderBy { get; set; }

        /// <summary>
        /// 页码（从 1 开始），不传默认 1<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小，不传默认 20，最大 100，超出返回 400<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequest" /> class.
        /// </summary>
        /// <param name="timeRange">
        /// 查询时间范围（可整体省略）。省略时按 [开启采集时间, 当前时间] 合成。
        /// </param>
        /// <param name="filter">
        /// 筛选条件（可整体省略）。任一字段缺省或传空数组均视为不按该维度筛选。
        /// </param>
        /// <param name="orderBy">
        /// 排序规则，格式 `字段:方向`，多字段以逗号分隔。允许字段：startTime、userName；允许方向：asc、desc。默认 startTime:desc<br/>
        /// Example: startTime:desc
        /// </param>
        /// <param name="pageNum">
        /// 页码（从 1 开始），不传默认 1<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，不传默认 20，最大 100，超出返回 400<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuerySessionLogsRequest(
            global::WorkBuddy.Admin.QuerySessionLogsRequestTimeRange? timeRange,
            global::WorkBuddy.Admin.QuerySessionLogsRequestFilter? filter,
            string? orderBy,
            int? pageNum,
            int? pageSize)
        {
            this.TimeRange = timeRange;
            this.Filter = filter;
            this.OrderBy = orderBy;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequest" /> class.
        /// </summary>
        public QuerySessionLogsRequest()
        {
        }

    }
}