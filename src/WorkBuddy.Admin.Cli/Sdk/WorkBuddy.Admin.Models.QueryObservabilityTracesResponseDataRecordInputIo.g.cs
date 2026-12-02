
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 输入内容定位信息（无输入时不返回）
    /// </summary>
    public sealed partial class QueryObservabilityTracesResponseDataRecordInputIo
    {
        /// <summary>
        /// 摘要文本（同 input）<br/>
        /// Example: 帮我重构这段代码…
        /// </summary>
        /// <example>帮我重构这段代码…</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// 承载内容的 span ID<br/>
        /// Example: a1b2c3d4
        /// </summary>
        /// <example>a1b2c3d4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("spanId")]
        public string? SpanId { get; set; }

        /// <summary>
        /// 命中的 span 字段名<br/>
        /// Example: gen_ai.current_input
        /// </summary>
        /// <example>gen_ai.current_input</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        public string? Field { get; set; }

        /// <summary>
        /// 原文是否超长被截断<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("truncated")]
        public bool? Truncated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseDataRecordInputIo" /> class.
        /// </summary>
        /// <param name="content">
        /// 摘要文本（同 input）<br/>
        /// Example: 帮我重构这段代码…
        /// </param>
        /// <param name="spanId">
        /// 承载内容的 span ID<br/>
        /// Example: a1b2c3d4
        /// </param>
        /// <param name="field">
        /// 命中的 span 字段名<br/>
        /// Example: gen_ai.current_input
        /// </param>
        /// <param name="truncated">
        /// 原文是否超长被截断<br/>
        /// Example: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityTracesResponseDataRecordInputIo(
            string? content,
            string? spanId,
            string? field,
            bool? truncated)
        {
            this.Content = content;
            this.SpanId = spanId;
            this.Field = field;
            this.Truncated = truncated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityTracesResponseDataRecordInputIo" /> class.
        /// </summary>
        public QueryObservabilityTracesResponseDataRecordInputIo()
        {
        }

    }
}