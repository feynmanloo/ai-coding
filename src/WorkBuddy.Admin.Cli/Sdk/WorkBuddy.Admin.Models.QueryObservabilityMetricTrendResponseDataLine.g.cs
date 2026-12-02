
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricTrendResponseDataLine
    {
        /// <summary>
        /// 指标名<br/>
        /// Example: model_request_count
        /// </summary>
        /// <example>model_request_count</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        public string? Metric { get; set; }

        /// <summary>
        /// 分组维度值（无分组时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </summary>
        /// <example>deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag")]
        public string? Tag { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("points")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLinePoint>? Points { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseDataLine" /> class.
        /// </summary>
        /// <param name="metric">
        /// 指标名<br/>
        /// Example: model_request_count
        /// </param>
        /// <param name="tag">
        /// 分组维度值（无分组时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </param>
        /// <param name="points"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricTrendResponseDataLine(
            string? metric,
            string? tag,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLinePoint>? points)
        {
            this.Metric = metric;
            this.Tag = tag;
            this.Points = points;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseDataLine" /> class.
        /// </summary>
        public QueryObservabilityMetricTrendResponseDataLine()
        {
        }

    }
}