
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 查询时间窗（可选，近 30 天内、跨度不超过 7 天）。推荐由列表行 startTimeMs / durationMs 推算（开始 − 1 小时 ~ 开始 + 耗时 + 1 小时）；不传默认近 7 天，此时开始时间早于 7 天前的 Trace 返回 404，查询 7 天前的 Trace 须传入
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailRequestRange
    {
        /// <summary>
        /// 开始时间（Unix 秒，不早于当前时间前 30 天；推荐 = 列表行 startTimeMs / 1000 − 3600）<br/>
        /// Example: 1755058800
        /// </summary>
        /// <example>1755058800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Start { get; set; }

        /// <summary>
        /// 结束时间（Unix 秒，跨度不超过 7 天；推荐 = min((startTimeMs + durationMs) / 1000 + 3600, 当前时间)）<br/>
        /// Example: 1755066004
        /// </summary>
        /// <example>1755066004</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailRequestRange" /> class.
        /// </summary>
        /// <param name="start">
        /// 开始时间（Unix 秒，不早于当前时间前 30 天；推荐 = 列表行 startTimeMs / 1000 − 3600）<br/>
        /// Example: 1755058800
        /// </param>
        /// <param name="end">
        /// 结束时间（Unix 秒，跨度不超过 7 天；推荐 = min((startTimeMs + durationMs) / 1000 + 3600, 当前时间)）<br/>
        /// Example: 1755066004
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailRequestRange(
            long start,
            long end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailRequestRange" /> class.
        /// </summary>
        public GetObservabilityTraceDetailRequestRange()
        {
        }

    }
}