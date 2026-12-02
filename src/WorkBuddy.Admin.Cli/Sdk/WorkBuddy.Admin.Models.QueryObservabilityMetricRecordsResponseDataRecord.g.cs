
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsResponseDataRecord
    {
        /// <summary>
        /// 分组维度值（无分组时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </summary>
        /// <example>deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag")]
        public string? Tag { get; set; }

        /// <summary>
        /// 按入参 metrics 顺序回填
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecordField>? Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseDataRecord" /> class.
        /// </summary>
        /// <param name="tag">
        /// 分组维度值（无分组时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </param>
        /// <param name="fields">
        /// 按入参 metrics 顺序回填
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricRecordsResponseDataRecord(
            string? tag,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponseDataRecordField>? fields)
        {
            this.Tag = tag;
            this.Fields = fields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseDataRecord" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsResponseDataRecord()
        {
        }

    }
}