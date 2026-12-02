
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailResponseData
    {
        /// <summary>
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </summary>
        /// <example>7d4bd495c4c1406296a2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceId")]
        public string? TraceId { get; set; }

        /// <summary>
        /// 根 span 名<br/>
        /// Example: workbuddy.chat
        /// </summary>
        /// <example>workbuddy.chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </summary>
        /// <example>1755062400123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTimeMs")]
        public long? StartTimeMs { get; set; }

        /// <summary>
        /// 总耗时（毫秒）<br/>
        /// Example: 4200
        /// </summary>
        /// <example>4200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// 任务状态<br/>
        /// Example: success
        /// </summary>
        /// <example>success</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus? Status { get; set; }

        /// <summary>
        /// 发起人用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 应用名称<br/>
        /// Example: workbuddy
        /// </summary>
        /// <example>workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentScene")]
        public string? AgentScene { get; set; }

        /// <summary>
        /// 业务场景<br/>
        /// Example: coding
        /// </summary>
        /// <example>coding</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("productScene")]
        public string? ProductScene { get; set; }

        /// <summary>
        /// 会话 ID（无会话时为 null）<br/>
        /// Example: conv-abc123
        /// </summary>
        /// <example>conv-abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// 根应用名<br/>
        /// Example: genai-workbuddy
        /// </summary>
        /// <example>genai-workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceName")]
        public string? ServiceName { get; set; }

        /// <summary>
        /// Trace 级错误信息（无错误时为空串）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errorMsg")]
        public string? ErrorMsg { get; set; }

        /// <summary>
        /// LLM 调用次数<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("llmCallCount")]
        public long? LlmCallCount { get; set; }

        /// <summary>
        /// 工具调用次数<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolCallCount")]
        public long? ToolCallCount { get; set; }

        /// <summary>
        /// 首 Token 耗时（毫秒）<br/>
        /// Example: 380
        /// </summary>
        /// <example>380</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftMs")]
        public long? TtftMs { get; set; }

        /// <summary>
        /// 跨应用数<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("applicationCnt")]
        public long? ApplicationCnt { get; set; }

        /// <summary>
        /// 头部摘要
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSummary? Summary { get; set; }

        /// <summary>
        /// span 列表（按 parentSpanId 建树）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spans")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpan>? Spans { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseData" /> class.
        /// </summary>
        /// <param name="traceId">
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="name">
        /// 根 span 名<br/>
        /// Example: workbuddy.chat
        /// </param>
        /// <param name="startTimeMs">
        /// 开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </param>
        /// <param name="durationMs">
        /// 总耗时（毫秒）<br/>
        /// Example: 4200
        /// </param>
        /// <param name="status">
        /// 任务状态<br/>
        /// Example: success
        /// </param>
        /// <param name="userId">
        /// 发起人用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="agentScene">
        /// 应用名称<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="productScene">
        /// 业务场景<br/>
        /// Example: coding
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID（无会话时为 null）<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="serviceName">
        /// 根应用名<br/>
        /// Example: genai-workbuddy
        /// </param>
        /// <param name="errorMsg">
        /// Trace 级错误信息（无错误时为空串）
        /// </param>
        /// <param name="llmCallCount">
        /// LLM 调用次数<br/>
        /// Example: 3
        /// </param>
        /// <param name="toolCallCount">
        /// 工具调用次数<br/>
        /// Example: 5
        /// </param>
        /// <param name="ttftMs">
        /// 首 Token 耗时（毫秒）<br/>
        /// Example: 380
        /// </param>
        /// <param name="applicationCnt">
        /// 跨应用数<br/>
        /// Example: 1
        /// </param>
        /// <param name="summary">
        /// 头部摘要
        /// </param>
        /// <param name="spans">
        /// span 列表（按 parentSpanId 建树）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailResponseData(
            string? traceId,
            string? name,
            long? startTimeMs,
            long? durationMs,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataStatus? status,
            string? userId,
            string? agentScene,
            string? productScene,
            string? sessionId,
            string? serviceName,
            string? errorMsg,
            long? llmCallCount,
            long? toolCallCount,
            long? ttftMs,
            long? applicationCnt,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSummary? summary,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpan>? spans)
        {
            this.TraceId = traceId;
            this.Name = name;
            this.StartTimeMs = startTimeMs;
            this.DurationMs = durationMs;
            this.Status = status;
            this.UserId = userId;
            this.AgentScene = agentScene;
            this.ProductScene = productScene;
            this.SessionId = sessionId;
            this.ServiceName = serviceName;
            this.ErrorMsg = errorMsg;
            this.LlmCallCount = llmCallCount;
            this.ToolCallCount = toolCallCount;
            this.TtftMs = ttftMs;
            this.ApplicationCnt = applicationCnt;
            this.Summary = summary;
            this.Spans = spans;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseData" /> class.
        /// </summary>
        public GetObservabilityTraceDetailResponseData()
        {
        }

    }
}