
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestRange Range { get; set; }

        /// <summary>
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count, model_request_error_rate]
        /// </summary>
        /// <example>[model_request_count, model_request_error_rate]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Metrics { get; set; }

        /// <summary>
        /// 分组维度（缺省 = 整窗聚合）<br/>
        /// Example: genai.response.model
        /// </summary>
        /// <example>genai.response.model</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupBy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestGroupByJsonConverter))]
        public global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy? GroupBy { get; set; }

        /// <summary>
        /// TopN 条数（仅分组聚合有意义）<br/>
        /// Default Value: 10<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// TopN 排序
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orderBy")]
        public global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderBy? OrderBy { get; set; }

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
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequest" /> class.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count, model_request_error_rate]
        /// </param>
        /// <param name="groupBy">
        /// 分组维度（缺省 = 整窗聚合）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="limit">
        /// TopN 条数（仅分组聚合有意义）<br/>
        /// Default Value: 10<br/>
        /// Example: 10
        /// </param>
        /// <param name="orderBy">
        /// TopN 排序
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
        public QueryObservabilityMetricRecordsRequest(
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy? groupBy,
            int? limit,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderBy? orderBy,
            string? productScene,
            string? agentScene,
            string? taskScene)
        {
            this.Range = range ?? throw new global::System.ArgumentNullException(nameof(range));
            this.Metrics = metrics ?? throw new global::System.ArgumentNullException(nameof(metrics));
            this.GroupBy = groupBy;
            this.Limit = limit;
            this.OrderBy = orderBy;
            this.ProductScene = productScene;
            this.AgentScene = agentScene;
            this.TaskScene = taskScene;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequest" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsRequest()
        {
        }

    }
}