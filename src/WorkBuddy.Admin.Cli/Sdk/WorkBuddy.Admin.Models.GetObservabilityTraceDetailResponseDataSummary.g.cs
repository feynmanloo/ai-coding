
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 头部摘要
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailResponseDataSummary
    {
        /// <summary>
        /// 总耗时（毫秒）<br/>
        /// Example: 4200
        /// </summary>
        /// <example>4200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// 事件数<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventCount")]
        public long? EventCount { get; set; }

        /// <summary>
        /// 积分消耗<br/>
        /// Example: 1.57
        /// </summary>
        /// <example>1.57</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSummary" /> class.
        /// </summary>
        /// <param name="durationMs">
        /// 总耗时（毫秒）<br/>
        /// Example: 4200
        /// </param>
        /// <param name="eventCount">
        /// 事件数<br/>
        /// Example: 12
        /// </param>
        /// <param name="credits">
        /// 积分消耗<br/>
        /// Example: 1.57
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailResponseDataSummary(
            long? durationMs,
            long? eventCount,
            double? credits)
        {
            this.DurationMs = durationMs;
            this.EventCount = eventCount;
            this.Credits = credits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSummary" /> class.
        /// </summary>
        public GetObservabilityTraceDetailResponseDataSummary()
        {
        }

    }
}