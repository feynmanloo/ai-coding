
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 趋势数据
    /// </summary>
    public sealed partial class DashboardResponseTrends
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("series")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseTrendsSerie>? Series { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseTrends" /> class.
        /// </summary>
        /// <param name="series"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardResponseTrends(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.DashboardResponseTrendsSerie>? series)
        {
            this.Series = series;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardResponseTrends" /> class.
        /// </summary>
        public DashboardResponseTrends()
        {
        }

    }
}