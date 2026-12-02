
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsResponseDataRecordField
    {
        /// <summary>
        /// 指标名<br/>
        /// Example: model_request_count
        /// </summary>
        /// <example>model_request_count</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 当前窗口聚合值<br/>
        /// Example: 5120
        /// </summary>
        /// <example>5120</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public double? Value { get; set; }

        /// <summary>
        /// 单位（空串 / % / ms）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// 环比（null 表示上期基数为 0）<br/>
        /// Example: 0.1
        /// </summary>
        /// <example>0.1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("momRate")]
        public double? MomRate { get; set; }

        /// <summary>
        /// 昨日同比原始值<br/>
        /// Example: 4800
        /// </summary>
        /// <example>4800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("compareValue")]
        public double? CompareValue { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseDataRecordField" /> class.
        /// </summary>
        /// <param name="key">
        /// 指标名<br/>
        /// Example: model_request_count
        /// </param>
        /// <param name="value">
        /// 当前窗口聚合值<br/>
        /// Example: 5120
        /// </param>
        /// <param name="unit">
        /// 单位（空串 / % / ms）
        /// </param>
        /// <param name="momRate">
        /// 环比（null 表示上期基数为 0）<br/>
        /// Example: 0.1
        /// </param>
        /// <param name="compareValue">
        /// 昨日同比原始值<br/>
        /// Example: 4800
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricRecordsResponseDataRecordField(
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
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsResponseDataRecordField" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsResponseDataRecordField()
        {
        }

    }
}