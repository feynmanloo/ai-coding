
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Dashboard通用响应格式
    /// </summary>
    public sealed partial class DashboardResponse
    {
        /// <summary>
        /// 指标卡汇总
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::WorkBuddy.Admin.DashboardResponseSummary? Summary { get; set; }

        /// <summary>
        /// 图表数据
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charts")]
        public global::WorkBuddy.Admin.DashboardResponseCharts? Charts { get; set; }

        /// <summary>
        /// 趋势数据
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trends")]
        public global::WorkBuddy.Admin.DashboardResponseTrends? Trends { get; set; }

        /// <summary>
        /// 维度信息
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimension")]
        public global::WorkBuddy.Admin.DashboardResponseDimension? Dimension { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponse" /> class.
        /// </summary>
        /// <param name="summary">
        /// 指标卡汇总
        /// </param>
        /// <param name="charts">
        /// 图表数据
        /// </param>
        /// <param name="trends">
        /// 趋势数据
        /// </param>
        /// <param name="dimension">
        /// 维度信息
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardResponse(
            global::WorkBuddy.Admin.DashboardResponseSummary? summary,
            global::WorkBuddy.Admin.DashboardResponseCharts? charts,
            global::WorkBuddy.Admin.DashboardResponseTrends? trends,
            global::WorkBuddy.Admin.DashboardResponseDimension? dimension)
        {
            this.Summary = summary;
            this.Charts = charts;
            this.Trends = trends;
            this.Dimension = dimension;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponse" /> class.
        /// </summary>
        public DashboardResponse()
        {
        }

    }
}