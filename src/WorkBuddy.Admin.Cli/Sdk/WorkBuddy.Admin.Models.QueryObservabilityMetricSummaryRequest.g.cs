
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricSummaryRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequestRange Range { get; set; }

        /// <summary>
        /// 指标名列表（白名单校验，见接口说明）<br/>
        /// Example: [genai_request_count, genai_request_error_rate]
        /// </summary>
        /// <example>[genai_request_count, genai_request_error_rate]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Metrics { get; set; }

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
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryRequest" /> class.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单校验，见接口说明）<br/>
        /// Example: [genai_request_count, genai_request_error_rate]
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
        public QueryObservabilityMetricSummaryRequest(
            global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            string? productScene,
            string? agentScene,
            string? taskScene)
        {
            this.Range = range ?? throw new global::System.ArgumentNullException(nameof(range));
            this.Metrics = metrics ?? throw new global::System.ArgumentNullException(nameof(metrics));
            this.ProductScene = productScene;
            this.AgentScene = agentScene;
            this.TaskScene = taskScene;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryRequest" /> class.
        /// </summary>
        public QueryObservabilityMetricSummaryRequest()
        {
        }

    }
}