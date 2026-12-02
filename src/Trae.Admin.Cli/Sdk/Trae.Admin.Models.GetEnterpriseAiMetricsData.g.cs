
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseAiMetricsData
    {
        /// <summary>
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        public global::Trae.Admin.StatisticsAiMetrics? Metrics { get; set; }

        /// <summary>
        /// 按天拆分的逐日数据。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_trend")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? DailyTrend { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseAiMetricsData" /> class.
        /// </summary>
        /// <param name="metrics">
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </param>
        /// <param name="dailyTrend">
        /// 按天拆分的逐日数据。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseAiMetricsData(
            global::Trae.Admin.StatisticsAiMetrics? metrics,
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? dailyTrend)
        {
            this.Metrics = metrics;
            this.DailyTrend = dailyTrend;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseAiMetricsData" /> class.
        /// </summary>
        public GetEnterpriseAiMetricsData()
        {
        }

    }
}