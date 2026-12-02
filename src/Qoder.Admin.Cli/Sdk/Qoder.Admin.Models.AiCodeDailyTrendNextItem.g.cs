
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单日 Tab 补全接受率数据。
    /// </summary>
    public sealed partial class AiCodeDailyTrendNextItem
    {
        /// <summary>
        /// 日期（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("date")]
        public global::System.DateTime? Date { get; set; }

        /// <summary>
        /// 建议次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextSuggestedCount")]
        public long? NextSuggestedCount { get; set; }

        /// <summary>
        /// 接受次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextAcceptedCount")]
        public long? NextAcceptedCount { get; set; }

        /// <summary>
        /// 接受率（百分比）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextAcceptRate")]
        public double? NextAcceptRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendNextItem" /> class.
        /// </summary>
        /// <param name="date">
        /// 日期（ISO 8601）。
        /// </param>
        /// <param name="nextSuggestedCount">
        /// 建议次数。
        /// </param>
        /// <param name="nextAcceptedCount">
        /// 接受次数。
        /// </param>
        /// <param name="nextAcceptRate">
        /// 接受率（百分比）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeDailyTrendNextItem(
            global::System.DateTime? date,
            long? nextSuggestedCount,
            long? nextAcceptedCount,
            double? nextAcceptRate)
        {
            this.Date = date;
            this.NextSuggestedCount = nextSuggestedCount;
            this.NextAcceptedCount = nextAcceptedCount;
            this.NextAcceptRate = nextAcceptRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendNextItem" /> class.
        /// </summary>
        public AiCodeDailyTrendNextItem()
        {
        }

    }
}