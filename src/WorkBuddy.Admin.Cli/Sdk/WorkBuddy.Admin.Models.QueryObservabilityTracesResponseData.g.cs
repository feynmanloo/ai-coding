
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityTracesResponseData
    {
        /// <summary>
        /// 符合筛选条件的总记录数（游标翻页时统计临时失败返回 0，请沿用首页值）<br/>
        /// Example: 128
        /// </summary>
        /// <example>128</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 是否还有下一页<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasMore")]
        public bool? HasMore { get; set; }

        /// <summary>
        /// 下一页游标（作为下次请求的 cursor 传入）；空串表示没有更多数据<br/>
        /// Example: ZGVzYzoxNzU1MDYyNDAwOjdkNGJkNDk1OmExYjJjM2Q0
        /// </summary>
        /// <example>ZGVzYzoxNzU1MDYyNDAwOjdkNGJkNDk1OmExYjJjM2Q0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// 总数是否为估算值（当前恒 false）<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalIsEstimated")]
        public bool? TotalIsEstimated { get; set; }

        /// <summary>
        /// Trace 列表，按开始时间倒序
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("records")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecord>? Records { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseData" /> class.
        /// </summary>
        /// <param name="total">
        /// 符合筛选条件的总记录数（游标翻页时统计临时失败返回 0，请沿用首页值）<br/>
        /// Example: 128
        /// </param>
        /// <param name="hasMore">
        /// 是否还有下一页<br/>
        /// Example: true
        /// </param>
        /// <param name="nextCursor">
        /// 下一页游标（作为下次请求的 cursor 传入）；空串表示没有更多数据<br/>
        /// Example: ZGVzYzoxNzU1MDYyNDAwOjdkNGJkNDk1OmExYjJjM2Q0
        /// </param>
        /// <param name="totalIsEstimated">
        /// 总数是否为估算值（当前恒 false）<br/>
        /// Example: false
        /// </param>
        /// <param name="records">
        /// Trace 列表，按开始时间倒序
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityTracesResponseData(
            long? total,
            bool? hasMore,
            string? nextCursor,
            bool? totalIsEstimated,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecord>? records)
        {
            this.Total = total;
            this.HasMore = hasMore;
            this.NextCursor = nextCursor;
            this.TotalIsEstimated = totalIsEstimated;
            this.Records = records;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseData" /> class.
        /// </summary>
        public QueryObservabilityTracesResponseData()
        {
        }

    }
}