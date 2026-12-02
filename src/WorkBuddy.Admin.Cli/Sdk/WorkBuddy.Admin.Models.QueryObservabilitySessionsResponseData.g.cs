
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilitySessionsResponseData
    {
        /// <summary>
        /// 符合筛选条件的总会话数<br/>
        /// Example: 64
        /// </summary>
        /// <example>64</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 是否还有下一页<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasMore")]
        public bool? HasMore { get; set; }

        /// <summary>
        /// 整个筛选范围的平均会话时长（毫秒）<br/>
        /// Example: 186000
        /// </summary>
        /// <example>186000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("avgDurationMs")]
        public long? AvgDurationMs { get; set; }

        /// <summary>
        /// 会话列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("records")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilitySessionsResponseDataRecord>? Records { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsResponseData" /> class.
        /// </summary>
        /// <param name="total">
        /// 符合筛选条件的总会话数<br/>
        /// Example: 64
        /// </param>
        /// <param name="hasMore">
        /// 是否还有下一页<br/>
        /// Example: false
        /// </param>
        /// <param name="avgDurationMs">
        /// 整个筛选范围的平均会话时长（毫秒）<br/>
        /// Example: 186000
        /// </param>
        /// <param name="records">
        /// 会话列表
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilitySessionsResponseData(
            long? total,
            bool? hasMore,
            long? avgDurationMs,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilitySessionsResponseDataRecord>? records)
        {
            this.Total = total;
            this.HasMore = hasMore;
            this.AvgDurationMs = avgDurationMs;
            this.Records = records;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsResponseData" /> class.
        /// </summary>
        public QueryObservabilitySessionsResponseData()
        {
        }

    }
}