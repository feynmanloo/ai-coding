
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ExportObservabilityTracesRequestTrace
    {
        /// <summary>
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </summary>
        /// <example>7d4bd495c4c1406296a2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TraceId { get; set; }

        /// <summary>
        /// 列表行开始时间（Unix 毫秒，近 30 天内）<br/>
        /// Example: 1755062400123
        /// </summary>
        /// <example>1755062400123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTimeMs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long StartTimeMs { get; set; }

        /// <summary>
        /// 列表行耗时（毫秒，缺省 0）<br/>
        /// Example: 4200
        /// </summary>
        /// <example>4200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportObservabilityTracesRequestTrace" /> class.
        /// </summary>
        /// <param name="traceId">
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="startTimeMs">
        /// 列表行开始时间（Unix 毫秒，近 30 天内）<br/>
        /// Example: 1755062400123
        /// </param>
        /// <param name="durationMs">
        /// 列表行耗时（毫秒，缺省 0）<br/>
        /// Example: 4200
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExportObservabilityTracesRequestTrace(
            string traceId,
            long startTimeMs,
            long? durationMs)
        {
            this.TraceId = traceId ?? throw new global::System.ArgumentNullException(nameof(traceId));
            this.StartTimeMs = startTimeMs;
            this.DurationMs = durationMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportObservabilityTracesRequestTrace" /> class.
        /// </summary>
        public ExportObservabilityTracesRequestTrace()
        {
        }

    }
}