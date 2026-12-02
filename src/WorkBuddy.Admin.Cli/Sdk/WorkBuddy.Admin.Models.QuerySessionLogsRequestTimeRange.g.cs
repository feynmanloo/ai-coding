
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 查询时间范围（可整体省略）。省略时按 [开启采集时间, 当前时间] 合成。
    /// </summary>
    public sealed partial class QuerySessionLogsRequestTimeRange
    {
        /// <summary>
        /// 开始时间（含），格式 YYYY-MM-DD HH:mm:ss，服务端本地时区<br/>
        /// Example: 2026-08-13 00:00:00
        /// </summary>
        /// <example>2026-08-13 00:00:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        public string? StartTime { get; set; }

        /// <summary>
        /// 结束时间（含），格式 YYYY-MM-DD HH:mm:ss，服务端本地时区<br/>
        /// Example: 2026-08-13 23:59:59
        /// </summary>
        /// <example>2026-08-13 23:59:59</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        public string? EndTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequestTimeRange" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 开始时间（含），格式 YYYY-MM-DD HH:mm:ss，服务端本地时区<br/>
        /// Example: 2026-08-13 00:00:00
        /// </param>
        /// <param name="endTime">
        /// 结束时间（含），格式 YYYY-MM-DD HH:mm:ss，服务端本地时区<br/>
        /// Example: 2026-08-13 23:59:59
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuerySessionLogsRequestTimeRange(
            string? startTime,
            string? endTime)
        {
            this.StartTime = startTime;
            this.EndTime = endTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequestTimeRange" /> class.
        /// </summary>
        public QuerySessionLogsRequestTimeRange()
        {
        }

    }
}