
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetObservabilityTraceDetailResponseDataSpanEvent
    {
        /// <summary>
        /// 事件名<br/>
        /// Example: exception
        /// </summary>
        /// <example>exception</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 事件时间（Unix 毫秒）<br/>
        /// Example: 1755062401000
        /// </summary>
        /// <example>1755062401000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestampMs")]
        public long? TimestampMs { get; set; }

        /// <summary>
        /// 事件属性
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.Dictionary<string, string>? Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpanEvent" /> class.
        /// </summary>
        /// <param name="name">
        /// 事件名<br/>
        /// Example: exception
        /// </param>
        /// <param name="timestampMs">
        /// 事件时间（Unix 毫秒）<br/>
        /// Example: 1755062401000
        /// </param>
        /// <param name="fields">
        /// 事件属性
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetObservabilityTraceDetailResponseDataSpanEvent(
            string? name,
            long? timestampMs,
            global::System.Collections.Generic.Dictionary<string, string>? fields)
        {
            this.Name = name;
            this.TimestampMs = timestampMs;
            this.Fields = fields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetObservabilityTraceDetailResponseDataSpanEvent" /> class.
        /// </summary>
        public GetObservabilityTraceDetailResponseDataSpanEvent()
        {
        }

    }
}