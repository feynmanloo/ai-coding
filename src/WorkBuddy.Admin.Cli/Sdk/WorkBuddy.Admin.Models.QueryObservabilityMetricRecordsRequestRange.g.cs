
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsRequestRange
    {
        /// <summary>
        /// 开始时间（Unix 秒，不早于当前时间前 30 天；单次跨度不超过 7 天）<br/>
        /// Example: 1755062400
        /// </summary>
        /// <example>1755062400</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Start { get; set; }

        /// <summary>
        /// 结束时间（Unix 秒）<br/>
        /// Example: 1755148800
        /// </summary>
        /// <example>1755148800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequestRange" /> class.
        /// </summary>
        /// <param name="start">
        /// 开始时间（Unix 秒，不早于当前时间前 30 天；单次跨度不超过 7 天）<br/>
        /// Example: 1755062400
        /// </param>
        /// <param name="end">
        /// 结束时间（Unix 秒）<br/>
        /// Example: 1755148800
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricRecordsRequestRange(
            long start,
            long end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequestRange" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsRequestRange()
        {
        }

    }
}