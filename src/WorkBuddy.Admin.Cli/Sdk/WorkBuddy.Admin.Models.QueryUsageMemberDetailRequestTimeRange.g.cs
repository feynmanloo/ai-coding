
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 查询时间范围（必填）。支持 RFC3339 / DateTime / DateOnly 三种格式。version=2 时：startTime 不可早于今天往前 90 天，且 startTime~endTime 跨度不超过 31 个日历日。
    /// </summary>
    public sealed partial class QueryUsageMemberDetailRequestTimeRange
    {
        /// <summary>
        /// 开始时间（含），如 2025-12-01T00:00:00+08:00<br/>
        /// Example: 2025-12-01T00:00:00+08:00
        /// </summary>
        /// <example>2025-12-01T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StartTime { get; set; }

        /// <summary>
        /// 结束时间（含），如 2025-12-31T23:59:59+08:00<br/>
        /// Example: 2025-12-31T23:59:59+08:00
        /// </summary>
        /// <example>2025-12-31T23:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailRequestTimeRange" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 开始时间（含），如 2025-12-01T00:00:00+08:00<br/>
        /// Example: 2025-12-01T00:00:00+08:00
        /// </param>
        /// <param name="endTime">
        /// 结束时间（含），如 2025-12-31T23:59:59+08:00<br/>
        /// Example: 2025-12-31T23:59:59+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberDetailRequestTimeRange(
            string startTime,
            string endTime)
        {
            this.StartTime = startTime ?? throw new global::System.ArgumentNullException(nameof(startTime));
            this.EndTime = endTime ?? throw new global::System.ArgumentNullException(nameof(endTime));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailRequestTimeRange" /> class.
        /// </summary>
        public QueryUsageMemberDetailRequestTimeRange()
        {
        }

    }
}