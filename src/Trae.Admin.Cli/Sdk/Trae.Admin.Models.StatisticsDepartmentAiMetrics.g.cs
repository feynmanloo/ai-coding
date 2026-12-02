
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个部门的 AI 使用数据。
    /// </summary>
    public sealed partial class StatisticsDepartmentAiMetrics
    {
        /// <summary>
        /// 部门的 ID，以十进制字符串返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 部门的名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_name")]
        public string? DepartmentName { get; set; }

        /// <summary>
        /// 部门的完整归属路径，各级部门名称以 `/` 分隔。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        public global::Trae.Admin.StatisticsAiMetrics? Metrics { get; set; }

        /// <summary>
        /// 部门的逐日数据。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_trend")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? DailyTrend { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsDepartmentAiMetrics" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 部门的 ID，以十进制字符串返回。
        /// </param>
        /// <param name="departmentName">
        /// 部门的名称。
        /// </param>
        /// <param name="fullPath">
        /// 部门的完整归属路径，各级部门名称以 `/` 分隔。
        /// </param>
        /// <param name="metrics">
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </param>
        /// <param name="dailyTrend">
        /// 部门的逐日数据。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsDepartmentAiMetrics(
            string? departmentId,
            string? departmentName,
            string? fullPath,
            global::Trae.Admin.StatisticsAiMetrics? metrics,
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? dailyTrend)
        {
            this.DepartmentId = departmentId;
            this.DepartmentName = departmentName;
            this.FullPath = fullPath;
            this.Metrics = metrics;
            this.DailyTrend = dailyTrend;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsDepartmentAiMetrics" /> class.
        /// </summary>
        public StatisticsDepartmentAiMetrics()
        {
        }

    }
}