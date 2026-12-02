
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityTraceStatsResponse2
    {
        /// <summary>
        /// 各指标为 { value: 当前值, momRate: 环比（null 表示上期基数为 0） }
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTraceStatsResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 各指标为 { value: 当前值, momRate: 环比（null 表示上期基数为 0） }
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityTraceStatsResponse2(
            global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTraceStatsResponse2" /> class.
        /// </summary>
        public QueryObservabilityTraceStatsResponse2()
        {
        }

    }
}