
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDepartmentAiMetricsData
    {
        /// <summary>
        /// 部门维度的结果列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departments")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentAiMetrics>? Departments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsData" /> class.
        /// </summary>
        /// <param name="departments">
        /// 部门维度的结果列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentAiMetricsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentAiMetrics>? departments)
        {
            this.Departments = departments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsData" /> class.
        /// </summary>
        public GetDepartmentAiMetricsData()
        {
        }

    }
}