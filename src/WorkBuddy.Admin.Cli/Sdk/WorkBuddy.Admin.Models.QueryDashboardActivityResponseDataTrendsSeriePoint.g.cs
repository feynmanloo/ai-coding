
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataTrendsSeriePoint
    {
        /// <summary>
        /// 时间点<br/>
        /// Example: 2025-03-20
        /// </summary>
        /// <example>2025-03-20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("time")]
        public string? Time { get; set; }

        /// <summary>
        /// 数值<br/>
        /// Example: 150
        /// </summary>
        /// <example>150</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public double? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataTrendsSeriePoint" /> class.
        /// </summary>
        /// <param name="time">
        /// 时间点<br/>
        /// Example: 2025-03-20
        /// </param>
        /// <param name="value">
        /// 数值<br/>
        /// Example: 150
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataTrendsSeriePoint(
            string? time,
            double? value)
        {
            this.Time = time;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataTrendsSeriePoint" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataTrendsSeriePoint()
        {
        }

    }
}