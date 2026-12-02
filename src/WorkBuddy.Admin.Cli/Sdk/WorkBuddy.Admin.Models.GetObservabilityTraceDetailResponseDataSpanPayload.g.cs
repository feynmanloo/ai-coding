
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailResponseDataSpanPayload
    {
        /// <summary>
        /// 技术名（prompt.0 / trace / error 等）<br/>
        /// Example: prompt.0
        /// </summary>
        /// <example>prompt.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// 语义类型<br/>
        /// Example: input
        /// </summary>
        /// <example>input</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetObservabilityTraceDetailResponseDataSpanPayloadKindJsonConverter))]
        public global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind? Kind { get; set; }

        /// <summary>
        /// 内容（`fields` 非空时为截断内容）<br/>
        /// Example: 帮我重构这段代码…
        /// </summary>
        /// <example>帮我重构这段代码…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// 是否错误内容<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("isError")]
        public bool? IsError { get; set; }

        /// <summary>
        /// 被截断的来源字段名（非空表示 content 为截断内容；为空表示 content 完整）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.IList<string>? Fields { get; set; }

        /// <summary>
        /// 内容来源的真实 span ID（USER / SYSTEM 合成节点用；缺省表示来源为本 span）<br/>
        /// Example: s-2
        /// </summary>
        /// <example>s-2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceSpanId")]
        public string? SourceSpanId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpanPayload" /> class.
        /// </summary>
        /// <param name="label">
        /// 技术名（prompt.0 / trace / error 等）<br/>
        /// Example: prompt.0
        /// </param>
        /// <param name="kind">
        /// 语义类型<br/>
        /// Example: input
        /// </param>
        /// <param name="content">
        /// 内容（`fields` 非空时为截断内容）<br/>
        /// Example: 帮我重构这段代码…
        /// </param>
        /// <param name="isError">
        /// 是否错误内容<br/>
        /// Example: false
        /// </param>
        /// <param name="fields">
        /// 被截断的来源字段名（非空表示 content 为截断内容；为空表示 content 完整）
        /// </param>
        /// <param name="sourceSpanId">
        /// 内容来源的真实 span ID（USER / SYSTEM 合成节点用；缺省表示来源为本 span）<br/>
        /// Example: s-2
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailResponseDataSpanPayload(
            string? label,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailResponseDataSpanPayloadKind? kind,
            string? content,
            bool? isError,
            global::System.Collections.Generic.IList<string>? fields,
            string? sourceSpanId)
        {
            this.Label = label;
            this.Kind = kind;
            this.Content = content;
            this.IsError = isError;
            this.Fields = fields;
            this.SourceSpanId = sourceSpanId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpanPayload" /> class.
        /// </summary>
        public GetObservabilityTraceDetailResponseDataSpanPayload()
        {
        }

    }
}