
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailResponseDataSpan
    {
        /// <summary>
        /// span ID<br/>
        /// Example: a1b2c3d4
        /// </summary>
        /// <example>a1b2c3d4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("spanId")]
        public string? SpanId { get; set; }

        /// <summary>
        /// 父 span ID（根 span 为 null）<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parentSpanId")]
        public string? ParentSpanId { get; set; }

        /// <summary>
        /// span 类型（无法判定时为空串）<br/>
        /// Example: llm
        /// </summary>
        /// <example>llm</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanKindJsonConverter))]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind? Kind { get; set; }

        /// <summary>
        /// span 名<br/>
        /// Example: chat deepseek-v4-flash
        /// </summary>
        /// <example>chat deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 副标题 / 动作描述
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// 开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </summary>
        /// <example>1755062400123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTimeMs")]
        public long? StartTimeMs { get; set; }

        /// <summary>
        /// 结束时间（Unix 毫秒）<br/>
        /// Example: 1755062401523
        /// </summary>
        /// <example>1755062401523</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTimeMs")]
        public long? EndTimeMs { get; set; }

        /// <summary>
        /// 耗时（毫秒）<br/>
        /// Example: 1400
        /// </summary>
        /// <example>1400</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// span 状态<br/>
        /// Example: success
        /// </summary>
        /// <example>success</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus? Status { get; set; }

        /// <summary>
        /// 错误原因（无错误时为 null）<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusMessage")]
        public string? StatusMessage { get; set; }

        /// <summary>
        /// 输入摘要（≤120 字符）<br/>
        /// Example: 帮我重构这段代码…
        /// </summary>
        /// <example>帮我重构这段代码…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputSummary")]
        public string? InputSummary { get; set; }

        /// <summary>
        /// 输出摘要（≤120 字符）<br/>
        /// Example: 好的，以下是重构建议…
        /// </summary>
        /// <example>好的，以下是重构建议…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputSummary")]
        public string? OutputSummary { get; set; }

        /// <summary>
        /// 输入 / 输出 / 错误内容块（无内容时不返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("payloads")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayload>? Payloads { get; set; }

        /// <summary>
        /// span 属性（无属性时不返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributes")]
        public global::System.Collections.Generic.Dictionary<string, string>? Attributes { get; set; }

        /// <summary>
        /// 模型名（仅 LLM 类 span；无数据时不返回）<br/>
        /// Example: deepseek-v4-flash
        /// </summary>
        /// <example>deepseek-v4-flash</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelName")]
        public string? ModelName { get; set; }

        /// <summary>
        /// 首 Token 耗时（毫秒；无数据时不返回）<br/>
        /// Example: 380
        /// </summary>
        /// <example>380</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttftMs")]
        public long? TtftMs { get; set; }

        /// <summary>
        /// 是否慢调用（无数据时不返回）<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("slow")]
        public bool? Slow { get; set; }

        /// <summary>
        /// 积分消耗<br/>
        /// Example: 0.52
        /// </summary>
        /// <example>0.52</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// span 事件明细（无事件时不返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanEvent>? Events { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpan" /> class.
        /// </summary>
        /// <param name="spanId">
        /// span ID<br/>
        /// Example: a1b2c3d4
        /// </param>
        /// <param name="parentSpanId">
        /// 父 span ID（根 span 为 null）<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="kind">
        /// span 类型（无法判定时为空串）<br/>
        /// Example: llm
        /// </param>
        /// <param name="name">
        /// span 名<br/>
        /// Example: chat deepseek-v4-flash
        /// </param>
        /// <param name="title">
        /// 副标题 / 动作描述
        /// </param>
        /// <param name="startTimeMs">
        /// 开始时间（Unix 毫秒）<br/>
        /// Example: 1755062400123
        /// </param>
        /// <param name="endTimeMs">
        /// 结束时间（Unix 毫秒）<br/>
        /// Example: 1755062401523
        /// </param>
        /// <param name="durationMs">
        /// 耗时（毫秒）<br/>
        /// Example: 1400
        /// </param>
        /// <param name="status">
        /// span 状态<br/>
        /// Example: success
        /// </param>
        /// <param name="statusMessage">
        /// 错误原因（无错误时为 null）<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="inputSummary">
        /// 输入摘要（≤120 字符）<br/>
        /// Example: 帮我重构这段代码…
        /// </param>
        /// <param name="outputSummary">
        /// 输出摘要（≤120 字符）<br/>
        /// Example: 好的，以下是重构建议…
        /// </param>
        /// <param name="payloads">
        /// 输入 / 输出 / 错误内容块（无内容时不返回）
        /// </param>
        /// <param name="attributes">
        /// span 属性（无属性时不返回）
        /// </param>
        /// <param name="modelName">
        /// 模型名（仅 LLM 类 span；无数据时不返回）<br/>
        /// Example: deepseek-v4-flash
        /// </param>
        /// <param name="ttftMs">
        /// 首 Token 耗时（毫秒；无数据时不返回）<br/>
        /// Example: 380
        /// </param>
        /// <param name="slow">
        /// 是否慢调用（无数据时不返回）<br/>
        /// Example: false
        /// </param>
        /// <param name="credits">
        /// 积分消耗<br/>
        /// Example: 0.52
        /// </param>
        /// <param name="events">
        /// span 事件明细（无事件时不返回）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailResponseDataSpan(
            string? spanId,
            string? parentSpanId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanKind? kind,
            string? name,
            string? title,
            long? startTimeMs,
            long? endTimeMs,
            long? durationMs,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanStatus? status,
            string? statusMessage,
            string? inputSummary,
            string? outputSummary,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayload>? payloads,
            global::System.Collections.Generic.Dictionary<string, string>? attributes,
            string? modelName,
            long? ttftMs,
            bool? slow,
            double? credits,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanEvent>? events)
        {
            this.SpanId = spanId;
            this.ParentSpanId = parentSpanId;
            this.Kind = kind;
            this.Name = name;
            this.Title = title;
            this.StartTimeMs = startTimeMs;
            this.EndTimeMs = endTimeMs;
            this.DurationMs = durationMs;
            this.Status = status;
            this.StatusMessage = statusMessage;
            this.InputSummary = inputSummary;
            this.OutputSummary = outputSummary;
            this.Payloads = payloads;
            this.Attributes = attributes;
            this.ModelName = modelName;
            this.TtftMs = ttftMs;
            this.Slow = slow;
            this.Credits = credits;
            this.Events = events;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpan" /> class.
        /// </summary>
        public GetObservabilityTraceDetailResponseDataSpan()
        {
        }

    }
}