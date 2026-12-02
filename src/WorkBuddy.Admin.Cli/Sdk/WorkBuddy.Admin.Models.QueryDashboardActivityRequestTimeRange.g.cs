
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 时间范围筛选
    /// </summary>
    public sealed partial class QueryDashboardActivityRequestTimeRange
    {
        /// <summary>
        /// 开始时间<br/>
        /// Example: 2025-11-20T00:00:00+08:00
        /// </summary>
        /// <example>2025-11-20T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间<br/>
        /// Example: 2025-12-19T23:59:59+08:00
        /// </summary>
        /// <example>2025-12-19T23:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityRequestTimeRange" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 开始时间<br/>
        /// Example: 2025-11-20T00:00:00+08:00
        /// </param>
        /// <param name="endTime">
        /// 结束时间<br/>
        /// Example: 2025-12-19T23:59:59+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityRequestTimeRange(
            global::System.DateTime startTime,
            global::System.DateTime endTime)
        {
            this.StartTime = startTime;
            this.EndTime = endTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityRequestTimeRange" /> class.
        /// </summary>
        public QueryDashboardActivityRequestTimeRange()
        {
        }

    }
}