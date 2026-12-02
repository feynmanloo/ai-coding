
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 各指标为 { value: 当前值, momRate: 环比（null 表示上期基数为 0） }
    /// </summary>
    public sealed partial class QueryObservabilityTraceStatsResponseData
    {
        /// <summary>
        /// 对话数<br/>
        /// Example: {"value":1024,"momRate":0.12}
        /// </summary>
        /// <example>{"value":1024,"momRate":0.12}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversations")]
        public object? Conversations { get; set; }

        /// <summary>
        /// 错误数（恒 0，字段保留兼容）<br/>
        /// Example: {"value":0,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":0,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public object? Errors { get; set; }

        /// <summary>
        /// 单次对话耗时 P50（毫秒）<br/>
        /// Example: {"value":3200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":3200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("p50LatencyMs")]
        public object? P50LatencyMs { get; set; }

        /// <summary>
        /// 单次对话耗时 P90（毫秒）<br/>
        /// Example: {"value":8600,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":8600,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("p90LatencyMs")]
        public object? P90LatencyMs { get; set; }

        /// <summary>
        /// 单次对话耗时 P99（毫秒）<br/>
        /// Example: {"value":15200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":15200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("p99LatencyMs")]
        public object? P99LatencyMs { get; set; }

        /// <summary>
        /// 首 Token 耗时 P50（毫秒）<br/>
        /// Example: {"value":480,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":480,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftP50Ms")]
        public object? TtftP50Ms { get; set; }

        /// <summary>
        /// 首 Token 耗时 P90（毫秒）<br/>
        /// Example: {"value":1200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":1200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftP90Ms")]
        public object? TtftP90Ms { get; set; }

        /// <summary>
        /// 首 Token 耗时 P99（毫秒）<br/>
        /// Example: {"value":2100,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"value":2100,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftP99Ms")]
        public object? TtftP99Ms { get; set; }

        /// <summary>
        /// 积分消耗<br/>
        /// Example: {"value":157.3,"momRate":-0.05}
        /// </summary>
        /// <example>{"value":157.3,"momRate":-0.05}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public object? Credits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTraceStatsResponseData" /> class.
        /// </summary>
        /// <param name="conversations">
        /// 对话数<br/>
        /// Example: {"value":1024,"momRate":0.12}
        /// </param>
        /// <param name="errors">
        /// 错误数（恒 0，字段保留兼容）<br/>
        /// Example: {"value":0,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="p50LatencyMs">
        /// 单次对话耗时 P50（毫秒）<br/>
        /// Example: {"value":3200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="p90LatencyMs">
        /// 单次对话耗时 P90（毫秒）<br/>
        /// Example: {"value":8600,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="p99LatencyMs">
        /// 单次对话耗时 P99（毫秒）<br/>
        /// Example: {"value":15200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="ttftP50Ms">
        /// 首 Token 耗时 P50（毫秒）<br/>
        /// Example: {"value":480,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="ttftP90Ms">
        /// 首 Token 耗时 P90（毫秒）<br/>
        /// Example: {"value":1200,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="ttftP99Ms">
        /// 首 Token 耗时 P99（毫秒）<br/>
        /// Example: {"value":2100,"momRate":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="credits">
        /// 积分消耗<br/>
        /// Example: {"value":157.3,"momRate":-0.05}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityTraceStatsResponseData(
            object? conversations,
            object? errors,
            object? p50LatencyMs,
            object? p90LatencyMs,
            object? p99LatencyMs,
            object? ttftP50Ms,
            object? ttftP90Ms,
            object? ttftP99Ms,
            object? credits)
        {
            this.Conversations = conversations;
            this.Errors = errors;
            this.P50LatencyMs = p50LatencyMs;
            this.P90LatencyMs = p90LatencyMs;
            this.P99LatencyMs = p99LatencyMs;
            this.TtftP50Ms = ttftP50Ms;
            this.TtftP90Ms = ttftP90Ms;
            this.TtftP99Ms = ttftP99Ms;
            this.Credits = credits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTraceStatsResponseData" /> class.
        /// </summary>
        public QueryObservabilityTraceStatsResponseData()
        {
        }

    }
}