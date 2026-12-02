
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 指标卡汇总
    /// </summary>
    public sealed partial class DashboardResponseSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseSummaryMetric>? Metrics { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseSummary" /> class.
        /// </summary>
        /// <param name="metrics"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardResponseSummary(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseSummaryMetric>? metrics)
        {
            this.Metrics = metrics;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseSummary" /> class.
        /// </summary>
        public DashboardResponseSummary()
        {
        }

    }
}