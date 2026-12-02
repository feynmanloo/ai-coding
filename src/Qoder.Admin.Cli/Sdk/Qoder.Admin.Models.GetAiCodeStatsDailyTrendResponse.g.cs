
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// AI 代码每日趋势。
    /// </summary>
    public sealed partial class GetAiCodeStatsDailyTrendResponse
    {
        /// <summary>
        /// AI 代码占比趋势（Chart 1）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendItem>? Items { get; set; }

        /// <summary>
        /// Agent 代码按语言分布趋势（Chart 2）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extItems")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendExtItem>? ExtItems { get; set; }

        /// <summary>
        /// Tab 补全接受率趋势（Chart 3）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextItems")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendNextItem>? NextItems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeStatsDailyTrendResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// AI 代码占比趋势（Chart 1）。
        /// </param>
        /// <param name="extItems">
        /// Agent 代码按语言分布趋势（Chart 2）。
        /// </param>
        /// <param name="nextItems">
        /// Tab 补全接受率趋势（Chart 3）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAiCodeStatsDailyTrendResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendItem>? items,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendExtItem>? extItems,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeDailyTrendNextItem>? nextItems)
        {
            this.Items = items;
            this.ExtItems = extItems;
            this.NextItems = nextItems;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeStatsDailyTrendResponse" /> class.
        /// </summary>
        public GetAiCodeStatsDailyTrendResponse()
        {
        }

    }
}