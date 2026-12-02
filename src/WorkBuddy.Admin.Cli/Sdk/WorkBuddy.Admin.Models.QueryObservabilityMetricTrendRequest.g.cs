
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricTrendRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestRange Range { get; set; }

        /// <summary>
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count]
        /// </summary>
        /// <example>[model_request_count]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Metrics { get; set; }

        /// <summary>
        /// 分组维度（缺省为单序列；不支持 department）<br/>
        /// Example: genai.response.model
        /// </summary>
        /// <example>genai.response.model</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupBy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGroupByJsonConverter))]
        public global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy? GroupBy { get; set; }

        /// <summary>
        /// 分桶粒度（非法值按 auto 处理）<br/>
        /// Default Value: auto<br/>
        /// Example: auto
        /// </summary>
        /// <example>auto</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("granularity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestGranularityJsonConverter))]
        public global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity? Granularity { get; set; }

        /// <summary>
        /// 自定义过滤条件（key / op 白名单校验，见接口说明）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>? Filters { get; set; }

        /// <summary>
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </summary>
        /// <example>coding</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("productScene")]
        public string? ProductScene { get; set; }

        /// <summary>
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </summary>
        /// <example>workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentScene")]
        public string? AgentScene { get; set; }

        /// <summary>
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </summary>
        /// <example>chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("taskScene")]
        public string? TaskScene { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendRequest" /> class.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count]
        /// </param>
        /// <param name="groupBy">
        /// 分组维度（缺省为单序列；不支持 department）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="granularity">
        /// 分桶粒度（非法值按 auto 处理）<br/>
        /// Default Value: auto<br/>
        /// Example: auto
        /// </param>
        /// <param name="filters">
        /// 自定义过滤条件（key / op 白名单校验，见接口说明）
        /// </param>
        /// <param name="productScene">
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </param>
        /// <param name="agentScene">
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="taskScene">
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricTrendRequest(
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy? groupBy,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity? granularity,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>? filters,
            string? productScene,
            string? agentScene,
            string? taskScene)
        {
            this.Range = range ?? throw new global::System.ArgumentNullException(nameof(range));
            this.Metrics = metrics ?? throw new global::System.ArgumentNullException(nameof(metrics));
            this.GroupBy = groupBy;
            this.Granularity = granularity;
            this.Filters = filters;
            this.ProductScene = productScene;
            this.AgentScene = agentScene;
            this.TaskScene = taskScene;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendRequest" /> class.
        /// </summary>
        public QueryObservabilityMetricTrendRequest()
        {
        }

    }
}