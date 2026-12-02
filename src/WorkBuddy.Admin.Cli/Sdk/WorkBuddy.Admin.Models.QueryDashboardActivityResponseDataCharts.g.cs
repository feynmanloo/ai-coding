
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 图表数据
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataCharts
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charts")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChart>? Charts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataCharts" /> class.
        /// </summary>
        /// <param name="charts"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataCharts(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryDashboardActivityResponseDataChartsChart>? charts)
        {
            this.Charts = charts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataCharts" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataCharts()
        {
        }

    }
}