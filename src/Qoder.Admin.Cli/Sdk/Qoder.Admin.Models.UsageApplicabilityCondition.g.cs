
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 资源包的消费适用条件。
    /// </summary>
    public sealed partial class UsageApplicabilityCondition
    {
        /// <summary>
        /// 适用维度名称，如 `model`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimension")]
        public string? Dimension { get; set; }

        /// <summary>
        /// 该维度允许的值或匹配表达式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedValues")]
        public global::System.Collections.Generic.IList<string>? AllowedValues { get; set; }

        /// <summary>
        /// `exact` 精确匹配或 `regex` 正则匹配；无法识别时为 `unknown`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("matchType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UsageApplicabilityConditionMatchTypeJsonConverter))]
        public global::Qoder.Admin.UsageApplicabilityConditionMatchType? MatchType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageApplicabilityCondition" /> class.
        /// </summary>
        /// <param name="dimension">
        /// 适用维度名称，如 `model`。
        /// </param>
        /// <param name="allowedValues">
        /// 该维度允许的值或匹配表达式。
        /// </param>
        /// <param name="matchType">
        /// `exact` 精确匹配或 `regex` 正则匹配；无法识别时为 `unknown`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageApplicabilityCondition(
            string? dimension,
            global::System.Collections.Generic.IList<string>? allowedValues,
            global::Qoder.Admin.UsageApplicabilityConditionMatchType? matchType)
        {
            this.Dimension = dimension;
            this.AllowedValues = allowedValues;
            this.MatchType = matchType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageApplicabilityCondition" /> class.
        /// </summary>
        public UsageApplicabilityCondition()
        {
        }

    }
}