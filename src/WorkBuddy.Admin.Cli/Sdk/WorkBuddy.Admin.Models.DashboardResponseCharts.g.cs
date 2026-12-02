
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 图表数据
    /// </summary>
    public sealed partial class DashboardResponseCharts
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charts")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseChartsChart>? Charts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseCharts" /> class.
        /// </summary>
        /// <param name="charts"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardResponseCharts(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseChartsChart>? charts)
        {
            this.Charts = charts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseCharts" /> class.
        /// </summary>
        public DashboardResponseCharts()
        {
        }

    }
}