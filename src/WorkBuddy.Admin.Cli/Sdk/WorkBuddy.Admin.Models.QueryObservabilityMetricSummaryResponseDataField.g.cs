
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricSummaryResponseDataField
    {
        /// <summary>
        /// 指标名<br/>
        /// Example: genai_request_count
        /// </summary>
        /// <example>genai_request_count</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 当前窗口值（数据源缺失时为 0）<br/>
        /// Example: 10240
        /// </summary>
        /// <example>10240</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public double? Value { get; set; }

        /// <summary>
        /// 单位（空串 / % / ms）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// 环比（null 表示上期基数为 0）<br/>
        /// Example: 0.12
        /// </summary>
        /// <example>0.12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("momRate")]
        public double? MomRate { get; set; }

        /// <summary>
        /// 昨日同比原始值（派生指标环比用；无数据时不返回）<br/>
        /// Example: 9800
        /// </summary>
        /// <example>9800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("compareValue")]
        public double? CompareValue { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryResponseDataField" /> class.
        /// </summary>
        /// <param name="key">
        /// 指标名<br/>
        /// Example: genai_request_count
        /// </param>
        /// <param name="value">
        /// 当前窗口值（数据源缺失时为 0）<br/>
        /// Example: 10240
        /// </param>
        /// <param name="unit">
        /// 单位（空串 / % / ms）
        /// </param>
        /// <param name="momRate">
        /// 环比（null 表示上期基数为 0）<br/>
        /// Example: 0.12
        /// </param>
        /// <param name="compareValue">
        /// 昨日同比原始值（派生指标环比用；无数据时不返回）<br/>
        /// Example: 9800
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricSummaryResponseDataField(
            string? key,
            double? value,
            string? unit,
            double? momRate,
            double? compareValue)
        {
            this.Key = key;
            this.Value = value;
            this.Unit = unit;
            this.MomRate = momRate;
            this.CompareValue = compareValue;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryResponseDataField" /> class.
        /// </summary>
        public QueryObservabilityMetricSummaryResponseDataField()
        {
        }

    }
}