
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityTracesResponseDataRecord
    {
        /// <summary>
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </summary>
        /// <example>7d4bd495c4c1406296a2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceId")]
        public string? TraceId { get; set; }

        /// <summary>
        /// 会话 ID（无会话时为 null）<br/>
        /// Example: conv-abc123
        /// </summary>
        /// <example>conv-abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// 输入内容摘要（120 字符截断）<br/>
        /// Example: 帮我重构这段代码…
        /// </summary>
        /// <example>帮我重构这段代码…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public string? Input { get; set; }

        /// <summary>
        /// 输出内容摘要（120 字符截断）<br/>
        /// Example: 好的，以下是重构建议…
        /// </summary>
        /// <example>好的，以下是重构建议…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        public string? Output { get; set; }

        /// <summary>
        /// 输入内容定位信息（无输入时不返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputIo")]
        public global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordInputIo? InputIo { get; set; }

        /// <summary>
        /// 输出内容定位信息（结构同 inputIo；无输出时不返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputIo")]
        public object? OutputIo { get; set; }

        /// <summary>
        /// 链路开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </summary>
        /// <example>1755062400123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTimeMs")]
        public long? StartTimeMs { get; set; }

        /// <summary>
        /// 链路结束时间（Unix 毫秒，= startTimeMs + durationMs；开始时间缺失时为 0）<br/>
        /// Example: 1755062404323
        /// </summary>
        /// <example>1755062404323</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTimeMs")]
        public long? EndTimeMs { get; set; }

        /// <summary>
        /// 总耗时（毫秒，对话内最晚 span 结束 − 最早 span 开始）<br/>
        /// Example: 4200
        /// </summary>
        /// <example>4200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// 模型名称（无数据时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </summary>
        /// <example>deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelName")]
        public string? ModelName { get; set; }

        /// <summary>
        /// 首 Token 耗时（毫秒；无数据时为 0）<br/>
        /// Example: 380
        /// </summary>
        /// <example>380</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftMs")]
        public long? TtftMs { get; set; }

        /// <summary>
        /// 用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 业务场景<br/>
        /// Example: coding
        /// </summary>
        /// <example>coding</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("productScene")]
        public string? ProductScene { get; set; }

        /// <summary>
        /// 任务场景<br/>
        /// Example: chat
        /// </summary>
        /// <example>chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("taskScene")]
        public string? TaskScene { get; set; }

        /// <summary>
        /// 任务状态（兼容保留：数据源当前不返回对话状态，恒为 success）<br/>
        /// Example: success
        /// </summary>
        /// <example>success</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityTracesResponseDataRecordStatusJsonConverter))]
        public global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus? Status { get; set; }

        /// <summary>
        /// 根 span 名（兼容保留，当前恒为空串）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 应用名称（兼容保留，数据源当前不返回，恒为空串；按应用名称过滤请使用入参 agentScene）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentScene")]
        public string? AgentScene { get; set; }

        /// <summary>
        /// 登录用户名（与管理后台「会话追踪」列表「用户 / ID」列同口径）。查不到登录名的用户（如已离职、无登录账号）为空串，请以 userId 为准。注意：与成员类接口中的 userName（昵称）含义不同<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// LLM 调用次数（兼容保留，当前恒为 0；可通过详情接口获取）<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("llmCallCount")]
        public long? LlmCallCount { get; set; }

        /// <summary>
        /// 工具调用次数（兼容保留，当前恒为 0；可通过详情接口获取）<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolCallCount")]
        public long? ToolCallCount { get; set; }

        /// <summary>
        /// 工具调用失败次数（兼容保留，当前恒为 0）<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolErrorCount")]
        public long? ToolErrorCount { get; set; }

        /// <summary>
        /// 事件数（兼容保留，恒为 0）<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventCount")]
        public long? EventCount { get; set; }

        /// <summary>
        /// 积分消耗（兼容保留，恒为 0）<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public long? Credits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseDataRecord" /> class.
        /// </summary>
        /// <param name="traceId">
        /// Trace ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID（无会话时为 null）<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="input">
        /// 输入内容摘要（120 字符截断）<br/>
        /// Example: 帮我重构这段代码…
        /// </param>
        /// <param name="output">
        /// 输出内容摘要（120 字符截断）<br/>
        /// Example: 好的，以下是重构建议…
        /// </param>
        /// <param name="inputIo">
        /// 输入内容定位信息（无输入时不返回）
        /// </param>
        /// <param name="outputIo">
        /// 输出内容定位信息（结构同 inputIo；无输出时不返回）
        /// </param>
        /// <param name="startTimeMs">
        /// 链路开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </param>
        /// <param name="endTimeMs">
        /// 链路结束时间（Unix 毫秒，= startTimeMs + durationMs；开始时间缺失时为 0）<br/>
        /// Example: 1755062404323
        /// </param>
        /// <param name="durationMs">
        /// 总耗时（毫秒，对话内最晚 span 结束 − 最早 span 开始）<br/>
        /// Example: 4200
        /// </param>
        /// <param name="modelName">
        /// 模型名称（无数据时为空串）<br/>
        /// Example: deepseek-v4-flash
        /// </param>
        /// <param name="ttftMs">
        /// 首 Token 耗时（毫秒；无数据时为 0）<br/>
        /// Example: 380
        /// </param>
        /// <param name="userId">
        /// 用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="productScene">
        /// 业务场景<br/>
        /// Example: coding
        /// </param>
        /// <param name="taskScene">
        /// 任务场景<br/>
        /// Example: chat
        /// </param>
        /// <param name="status">
        /// 任务状态（兼容保留：数据源当前不返回对话状态，恒为 success）<br/>
        /// Example: success
        /// </param>
        /// <param name="name">
        /// 根 span 名（兼容保留，当前恒为空串）
        /// </param>
        /// <param name="agentScene">
        /// 应用名称（兼容保留，数据源当前不返回，恒为空串；按应用名称过滤请使用入参 agentScene）
        /// </param>
        /// <param name="userName">
        /// 登录用户名（与管理后台「会话追踪」列表「用户 / ID」列同口径）。查不到登录名的用户（如已离职、无登录账号）为空串，请以 userId 为准。注意：与成员类接口中的 userName（昵称）含义不同<br/>
        /// Example: zhangsan
        /// </param>
        /// <param name="llmCallCount">
        /// LLM 调用次数（兼容保留，当前恒为 0；可通过详情接口获取）<br/>
        /// Example: 0
        /// </param>
        /// <param name="toolCallCount">
        /// 工具调用次数（兼容保留，当前恒为 0；可通过详情接口获取）<br/>
        /// Example: 0
        /// </param>
        /// <param name="toolErrorCount">
        /// 工具调用失败次数（兼容保留，当前恒为 0）<br/>
        /// Example: 0
        /// </param>
        /// <param name="eventCount">
        /// 事件数（兼容保留，恒为 0）<br/>
        /// Example: 0
        /// </param>
        /// <param name="credits">
        /// 积分消耗（兼容保留，恒为 0）<br/>
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityTracesResponseDataRecord(
            string? traceId,
            string? sessionId,
            string? input,
            string? output,
            global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordInputIo? inputIo,
            object? outputIo,
            long? startTimeMs,
            long? endTimeMs,
            long? durationMs,
            string? modelName,
            long? ttftMs,
            string? userId,
            string? productScene,
            string? taskScene,
            global::WorkBuddy.Admin.QueryObservabilityTracesResponseDataRecordStatus? status,
            string? name,
            string? agentScene,
            string? userName,
            long? llmCallCount,
            long? toolCallCount,
            long? toolErrorCount,
            long? eventCount,
            long? credits)
        {
            this.TraceId = traceId;
            this.SessionId = sessionId;
            this.Input = input;
            this.Output = output;
            this.InputIo = inputIo;
            this.OutputIo = outputIo;
            this.StartTimeMs = startTimeMs;
            this.EndTimeMs = endTimeMs;
            this.DurationMs = durationMs;
            this.ModelName = modelName;
            this.TtftMs = ttftMs;
            this.UserId = userId;
            this.ProductScene = productScene;
            this.TaskScene = taskScene;
            this.Status = status;
            this.Name = name;
            this.AgentScene = agentScene;
            this.UserName = userName;
            this.LlmCallCount = llmCallCount;
            this.ToolCallCount = toolCallCount;
            this.ToolErrorCount = toolErrorCount;
            this.EventCount = eventCount;
            this.Credits = credits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseDataRecord" /> class.
        /// </summary>
        public QueryObservabilityTracesResponseDataRecord()
        {
        }

    }
}