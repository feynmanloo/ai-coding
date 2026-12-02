
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricTrendRequestFilter
    {
        /// <summary>
        /// 过滤键（不支持 user.id）<br/>
        /// Example: genai.response.model
        /// </summary>
        /// <example>genai.response.model</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterKeyJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey Key { get; set; }

        /// <summary>
        /// 操作符<br/>
        /// Example: in
        /// </summary>
        /// <example>in</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("op")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricTrendRequestFilterOpJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp Op { get; set; }

        /// <summary>
        /// 过滤值（in 为逗号拼接多值）<br/>
        /// Example: deepseek-v4-flash,hunyuan-t1
        /// </summary>
        /// <example>deepseek-v4-flash,hunyuan-t1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendRequestFilter" /> class.
        /// </summary>
        /// <param name="key">
        /// 过滤键（不支持 user.id）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="op">
        /// 操作符<br/>
        /// Example: in
        /// </param>
        /// <param name="value">
        /// 过滤值（in 为逗号拼接多值）<br/>
        /// Example: deepseek-v4-flash,hunyuan-t1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricTrendRequestFilter(
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterKey key,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilterOp op,
            string value)
        {
            this.Key = key;
            this.Op = op;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricTrendRequestFilter" /> class.
        /// </summary>
        public QueryObservabilityMetricTrendRequestFilter()
        {
        }

    }
}