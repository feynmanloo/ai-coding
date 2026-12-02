
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailRequest
    {
        /// <summary>
        /// Trace ID（去除首尾空白后不能为空，最长 128 字符）<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </summary>
        /// <example>7d4bd495c4c1406296a2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TraceId { get; set; }

        /// <summary>
        /// 查询时间窗（可选，近 30 天内、跨度不超过 7 天）。推荐由列表行 startTimeMs / durationMs 推算（开始 − 1 小时 ~ 开始 + 耗时 + 1 小时）；不传默认近 7 天，此时开始时间早于 7 天前的 Trace 返回 404，查询 7 天前的 Trace 须传入
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("range")]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailRequestRange? Range { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailRequest" /> class.
        /// </summary>
        /// <param name="traceId">
        /// Trace ID（去除首尾空白后不能为空，最长 128 字符）<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="range">
        /// 查询时间窗（可选，近 30 天内、跨度不超过 7 天）。推荐由列表行 startTimeMs / durationMs 推算（开始 − 1 小时 ~ 开始 + 耗时 + 1 小时）；不传默认近 7 天，此时开始时间早于 7 天前的 Trace 返回 404，查询 7 天前的 Trace 须传入
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailRequest(
            string traceId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequestRange? range)
        {
            this.TraceId = traceId ?? throw new global::System.ArgumentNullException(nameof(traceId));
            this.Range = range;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailRequest" /> class.
        /// </summary>
        public GetObservabilityTraceDetailRequest()
        {
        }

    }
}