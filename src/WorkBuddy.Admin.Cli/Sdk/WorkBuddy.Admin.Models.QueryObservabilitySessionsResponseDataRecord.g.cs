
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilitySessionsResponseDataRecord
    {
        /// <summary>
        /// 会话 ID<br/>
        /// Example: conv-abc123
        /// </summary>
        /// <example>conv-abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversationId")]
        public string? ConversationId { get; set; }

        /// <summary>
        /// 会话名称（GlobalSessionName 直映，会话最早 LLM 输入摘要，可为空）<br/>
        /// Example: 帮我重构这段代码
        /// </summary>
        /// <example>帮我重构这段代码</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("globalSessionName")]
        public string? GlobalSessionName { get; set; }

        /// <summary>
        /// 用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 登录用户名（口径同「查询对话 Trace 列表」的 userName）。查不到登录名的用户为空串，请以 userId 为准。注意：与成员类接口中的 userName（昵称）含义不同<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// 服务名<br/>
        /// Example: genai-workbuddy
        /// </summary>
        /// <example>genai-workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceName")]
        public string? ServiceName { get; set; }

        /// <summary>
        /// 应用名称<br/>
        /// Example: workbuddy
        /// </summary>
        /// <example>workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentName")]
        public string? AgentName { get; set; }

        /// <summary>
        /// 业务场景<br/>
        /// Example: coding
        /// </summary>
        /// <example>coding</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario")]
        public string? Scenario { get; set; }

        /// <summary>
        /// 任务场景<br/>
        /// Example: chat
        /// </summary>
        /// <example>chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("taskScene")]
        public string? TaskScene { get; set; }

        /// <summary>
        /// 会话开始时间（GlobalStartTime，Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </summary>
        /// <example>1755062400123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("globalStartTimeMs")]
        public long? GlobalStartTimeMs { get; set; }

        /// <summary>
        /// 会话最晚活动时间（GlobalLastActiveTime，Unix 毫秒）<br/>
        /// Example: 1755067800456
        /// </summary>
        /// <example>1755067800456</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("globalLastActiveTimeMs")]
        public long? GlobalLastActiveTimeMs { get; set; }

        /// <summary>
        /// 会话最晚结束时间（GlobalLastEndTime，Unix 毫秒；未上报时为 0）<br/>
        /// Example: 1755067845456
        /// </summary>
        /// <example>1755067845456</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("globalLastEndTimeMs")]
        public long? GlobalLastEndTimeMs { get; set; }

        /// <summary>
        /// 会话总时长（毫秒）<br/>
        /// Example: 5400333
        /// </summary>
        /// <example>5400333</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// 对话轮次<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("rounds")]
        public long? Rounds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsResponseDataRecord" /> class.
        /// </summary>
        /// <param name="conversationId">
        /// 会话 ID<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="globalSessionName">
        /// 会话名称（GlobalSessionName 直映，会话最早 LLM 输入摘要，可为空）<br/>
        /// Example: 帮我重构这段代码
        /// </param>
        /// <param name="userId">
        /// 用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="userName">
        /// 登录用户名（口径同「查询对话 Trace 列表」的 userName）。查不到登录名的用户为空串，请以 userId 为准。注意：与成员类接口中的 userName（昵称）含义不同<br/>
        /// Example: zhangsan
        /// </param>
        /// <param name="serviceName">
        /// 服务名<br/>
        /// Example: genai-workbuddy
        /// </param>
        /// <param name="agentName">
        /// 应用名称<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="scenario">
        /// 业务场景<br/>
        /// Example: coding
        /// </param>
        /// <param name="taskScene">
        /// 任务场景<br/>
        /// Example: chat
        /// </param>
        /// <param name="globalStartTimeMs">
        /// 会话开始时间（GlobalStartTime，Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </param>
        /// <param name="globalLastActiveTimeMs">
        /// 会话最晚活动时间（GlobalLastActiveTime，Unix 毫秒）<br/>
        /// Example: 1755067800456
        /// </param>
        /// <param name="globalLastEndTimeMs">
        /// 会话最晚结束时间（GlobalLastEndTime，Unix 毫秒；未上报时为 0）<br/>
        /// Example: 1755067845456
        /// </param>
        /// <param name="durationMs">
        /// 会话总时长（毫秒）<br/>
        /// Example: 5400333
        /// </param>
        /// <param name="rounds">
        /// 对话轮次<br/>
        /// Example: 12
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilitySessionsResponseDataRecord(
            string? conversationId,
            string? globalSessionName,
            string? userId,
            string? userName,
            string? serviceName,
            string? agentName,
            string? scenario,
            string? taskScene,
            long? globalStartTimeMs,
            long? globalLastActiveTimeMs,
            long? globalLastEndTimeMs,
            long? durationMs,
            long? rounds)
        {
            this.ConversationId = conversationId;
            this.GlobalSessionName = globalSessionName;
            this.UserId = userId;
            this.UserName = userName;
            this.ServiceName = serviceName;
            this.AgentName = agentName;
            this.Scenario = scenario;
            this.TaskScene = taskScene;
            this.GlobalStartTimeMs = globalStartTimeMs;
            this.GlobalLastActiveTimeMs = globalLastActiveTimeMs;
            this.GlobalLastEndTimeMs = globalLastEndTimeMs;
            this.DurationMs = durationMs;
            this.Rounds = rounds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsResponseDataRecord" /> class.
        /// </summary>
        public QueryObservabilitySessionsResponseDataRecord()
        {
        }

    }
}