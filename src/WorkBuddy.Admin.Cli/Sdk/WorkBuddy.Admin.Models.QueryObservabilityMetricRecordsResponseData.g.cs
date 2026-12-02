
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsResponseData
    {
        /// <summary>
        /// 分组 TopN 顺序（服务端排序）；整窗聚合恒 1 条
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("records")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecord>? Records { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseData" /> class.
        /// </summary>
        /// <param name="records">
        /// 分组 TopN 顺序（服务端排序）；整窗聚合恒 1 条
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricRecordsResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecord>? records)
        {
            this.Records = records;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseData" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsResponseData()
        {
        }

    }
}