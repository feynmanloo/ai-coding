
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricTrendResponseData
    {
        /// <summary>
        /// 实际分桶粒度（秒；auto 自适应后）<br/>
        /// Example: 300
        /// </summary>
        /// <example>300</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucketSeconds")]
        public long? BucketSeconds { get; set; }

        /// <summary>
        /// 时序序列（指标 × 分组值）；无数据桶不产出，按稀疏序列渲染
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lines")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLine>? Lines { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseData" /> class.
        /// </summary>
        /// <param name="bucketSeconds">
        /// 实际分桶粒度（秒；auto 自适应后）<br/>
        /// Example: 300
        /// </param>
        /// <param name="lines">
        /// 时序序列（指标 × 分组值）；无数据桶不产出，按稀疏序列渲染
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricTrendResponseData(
            long? bucketSeconds,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponseDataLine>? lines)
        {
            this.BucketSeconds = bucketSeconds;
            this.Lines = lines;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseData" /> class.
        /// </summary>
        public QueryObservabilityMetricTrendResponseData()
        {
        }

    }
}