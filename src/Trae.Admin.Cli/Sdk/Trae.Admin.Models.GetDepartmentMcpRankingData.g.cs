
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDepartmentMcpRankingData
    {
        /// <summary>
        /// 部门维度的结果列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_mcp_list")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentMcpRanking>? DepartmentMcpList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentMcpRankingData" /> class.
        /// </summary>
        /// <param name="departmentMcpList">
        /// 部门维度的结果列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentMcpRankingData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsDepartmentMcpRanking>? departmentMcpList)
        {
            this.DepartmentMcpList = departmentMcpList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentMcpRankingData" /> class.
        /// </summary>
        public GetDepartmentMcpRankingData()
        {
        }

    }
}