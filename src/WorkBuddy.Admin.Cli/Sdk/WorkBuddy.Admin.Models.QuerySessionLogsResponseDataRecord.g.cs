
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QuerySessionLogsResponseDataRecord
    {
        /// <summary>
        /// 会话请求 ID（请求级唯一标识），可作为「查询对话日志详情」的入参<br/>
        /// Example: a4bb92648751488f98d3c1e5b7a90f21
        /// </summary>
        /// <example>a4bb92648751488f98d3c1e5b7a90f21</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversationRequestId")]
        public string? ConversationRequestId { get; set; }

        /// <summary>
        /// 链路追踪 ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </summary>
        /// <example>7d4bd495c4c1406296a2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceId")]
        public string? TraceId { get; set; }

        /// <summary>
        /// 输入内容摘要（截断至 128 字符），完整内容请调详情接口<br/>
        /// Example: 你好
        /// </summary>
        /// <example>你好</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputTrunc")]
        public string? InputTrunc { get; set; }

        /// <summary>
        /// 模型名称<br/>
        /// Example: deepseek-v4-flash
        /// </summary>
        /// <example>deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelName")]
        public string? ModelName { get; set; }

        /// <summary>
        /// 操作端<br/>
        /// Example: WorkBuddy
        /// </summary>
        /// <example>WorkBuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientType")]
        public string? ClientType { get; set; }

        /// <summary>
        /// 请求人名称<br/>
        /// Example: 自动化成员
        /// </summary>
        /// <example>自动化成员</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// 请求人用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 请求开始时间<br/>
        /// Example: 2026-08-13T20:18:41+08:00
        /// </summary>
        /// <example>2026-08-13T20:18:41+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        public string? StartTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsResponseDataRecord" /> class.
        /// </summary>
        /// <param name="conversationRequestId">
        /// 会话请求 ID（请求级唯一标识），可作为「查询对话日志详情」的入参<br/>
        /// Example: a4bb92648751488f98d3c1e5b7a90f21
        /// </param>
        /// <param name="traceId">
        /// 链路追踪 ID<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="inputTrunc">
        /// 输入内容摘要（截断至 128 字符），完整内容请调详情接口<br/>
        /// Example: 你好
        /// </param>
        /// <param name="modelName">
        /// 模型名称<br/>
        /// Example: deepseek-v4-flash
        /// </param>
        /// <param name="clientType">
        /// 操作端<br/>
        /// Example: WorkBuddy
        /// </param>
        /// <param name="userName">
        /// 请求人名称<br/>
        /// Example: 自动化成员
        /// </param>
        /// <param name="userId">
        /// 请求人用户 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="startTime">
        /// 请求开始时间<br/>
        /// Example: 2026-08-13T20:18:41+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuerySessionLogsResponseDataRecord(
            string? conversationRequestId,
            string? traceId,
            string? inputTrunc,
            string? modelName,
            string? clientType,
            string? userName,
            string? userId,
            string? startTime)
        {
            this.ConversationRequestId = conversationRequestId;
            this.TraceId = traceId;
            this.InputTrunc = inputTrunc;
            this.ModelName = modelName;
            this.ClientType = clientType;
            this.UserName = userName;
            this.UserId = userId;
            this.StartTime = startTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsResponseDataRecord" /> class.
        /// </summary>
        public QuerySessionLogsResponseDataRecord()
        {
        }

    }
}