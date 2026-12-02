
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataTrendsSerie
    {
        /// <summary>
        /// 趋势标识<br/>
        /// Example: activeUsers
        /// </summary>
        /// <example>activeUsers</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 趋势显示名称<br/>
        /// Example: 活跃用户趋势
        /// </summary>
        /// <example>活跃用户趋势</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 图表类型<br/>
        /// Example: line
        /// </summary>
        /// <example>line</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("points")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSeriePoint>? Points { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataTrendsSerie" /> class.
        /// </summary>
        /// <param name="key">
        /// 趋势标识<br/>
        /// Example: activeUsers
        /// </param>
        /// <param name="name">
        /// 趋势显示名称<br/>
        /// Example: 活跃用户趋势
        /// </param>
        /// <param name="type">
        /// 图表类型<br/>
        /// Example: line
        /// </param>
        /// <param name="points"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataTrendsSerie(
            string? key,
            string? name,
            string? type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataTrendsSeriePoint>? points)
        {
            this.Key = key;
            this.Name = name;
            this.Type = type;
            this.Points = points;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataTrendsSerie" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataTrendsSerie()
        {
        }

    }
}