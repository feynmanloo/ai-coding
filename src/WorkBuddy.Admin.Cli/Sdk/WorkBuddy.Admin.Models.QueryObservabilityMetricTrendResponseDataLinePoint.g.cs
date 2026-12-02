
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricTrendResponseDataLinePoint
    {
        /// <summary>
        /// 分桶时间（Unix 毫秒）<br/>
        /// Example: 1755062400000
        /// </summary>
        /// <example>1755062400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("t")]
        public long? T { get; set; }

        /// <summary>
        /// 桶值<br/>
        /// Example: 42
        /// </summary>
        /// <example>42</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("v")]
        public double? V { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseDataLinePoint" /> class.
        /// </summary>
        /// <param name="t">
        /// 分桶时间（Unix 毫秒）<br/>
        /// Example: 1755062400000
        /// </param>
        /// <param name="v">
        /// 桶值<br/>
        /// Example: 42
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricTrendResponseDataLinePoint(
            long? t,
            double? v)
        {
            this.T = t;
            this.V = v;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendResponseDataLinePoint" /> class.
        /// </summary>
        public QueryObservabilityMetricTrendResponseDataLinePoint()
        {
        }

    }
}