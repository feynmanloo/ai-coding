
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataSummaryMetric
    {
        /// <summary>
        /// 指标标识<br/>
        /// Example: activeUsers
        /// </summary>
        /// <example>activeUsers</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 指标显示名称<br/>
        /// Example: 活跃用户
        /// </summary>
        /// <example>活跃用户</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 当前值<br/>
        /// Example: 150
        /// </summary>
        /// <example>150</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("current")]
        public double? Current { get; set; }

        /// <summary>
        /// 上期值<br/>
        /// Example: 120
        /// </summary>
        /// <example>120</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous")]
        public double? Previous { get; set; }

        /// <summary>
        /// 增长率（百分比）<br/>
        /// Example: 25
        /// </summary>
        /// <example>25</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("growthRate")]
        public double? GrowthRate { get; set; }

        /// <summary>
        /// 变化类型<br/>
        /// Example: increase
        /// </summary>
        /// <example>increase</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryDashboardActivityResponseDataSummaryMetricChangeTypeJsonConverter))]
        public global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType? ChangeType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataSummaryMetric" /> class.
        /// </summary>
        /// <param name="key">
        /// 指标标识<br/>
        /// Example: activeUsers
        /// </param>
        /// <param name="name">
        /// 指标显示名称<br/>
        /// Example: 活跃用户
        /// </param>
        /// <param name="current">
        /// 当前值<br/>
        /// Example: 150
        /// </param>
        /// <param name="previous">
        /// 上期值<br/>
        /// Example: 120
        /// </param>
        /// <param name="growthRate">
        /// 增长率（百分比）<br/>
        /// Example: 25
        /// </param>
        /// <param name="changeType">
        /// 变化类型<br/>
        /// Example: increase
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataSummaryMetric(
            string? key,
            string? name,
            double? current,
            double? previous,
            double? growthRate,
            global::WorkBuddy.Admin.QueryDashboardActivityResponseDataSummaryMetricChangeType? changeType)
        {
            this.Key = key;
            this.Name = name;
            this.Current = current;
            this.Previous = previous;
            this.GrowthRate = growthRate;
            this.ChangeType = changeType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataSummaryMetric" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataSummaryMetric()
        {
        }

    }
}