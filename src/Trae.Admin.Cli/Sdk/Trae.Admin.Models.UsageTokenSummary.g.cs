
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Token 用量汇总信息。
    /// </summary>
    public sealed partial class UsageTokenSummary
    {
        /// <summary>
        /// 输入 Token 消耗总数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        public long? InputTokens { get; set; }

        /// <summary>
        /// 输出 Token 消耗总数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        public long? OutputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageTokenSummary" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// 输入 Token 消耗总数。
        /// </param>
        /// <param name="outputTokens">
        /// 输出 Token 消耗总数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageTokenSummary(
            long? inputTokens,
            long? outputTokens)
        {
            this.InputTokens = inputTokens;
            this.OutputTokens = outputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageTokenSummary" /> class.
        /// </summary>
        public UsageTokenSummary()
        {
        }

    }
}