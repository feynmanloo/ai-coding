
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataChartsChart
    {
        /// <summary>
        /// 图表标识<br/>
        /// Example: activeUserDistribution
        /// </summary>
        /// <example>activeUserDistribution</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 图表标题<br/>
        /// Example: 活跃用户分布
        /// </summary>
        /// <example>活跃用户分布</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// 图表类型<br/>
        /// Example: pie
        /// </summary>
        /// <example>pie</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataChartsChartTypeJsonConverter))]
        public global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType? Type { get; set; }

        /// <summary>
        /// 图表数据（根据type不同结构不同）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public object? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataChartsChart" /> class.
        /// </summary>
        /// <param name="key">
        /// 图表标识<br/>
        /// Example: activeUserDistribution
        /// </param>
        /// <param name="title">
        /// 图表标题<br/>
        /// Example: 活跃用户分布
        /// </param>
        /// <param name="type">
        /// 图表类型<br/>
        /// Example: pie
        /// </param>
        /// <param name="data">
        /// 图表数据（根据type不同结构不同）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataChartsChart(
            string? key,
            string? title,
            global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChartType? type,
            object? data)
        {
            this.Key = key;
            this.Title = title;
            this.Type = type;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataChartsChart" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataChartsChart()
        {
        }

    }
}