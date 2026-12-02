
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个部门的 MCP 使用排行。
    /// </summary>
    public sealed partial class StatisticsDepartmentMcpRanking
    {
        /// <summary>
        /// 部门的 ID。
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
        /// 该部门的 MCP 使用排行列表，按 `use_count` 降序，调用次数相同时按 `name` 升序。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_list")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? McpList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsDepartmentMcpRanking" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 部门的 ID。
        /// </param>
        /// <param name="departmentName">
        /// 部门的名称。
        /// </param>
        /// <param name="fullPath">
        /// 部门的完整归属路径，各级部门名称以 `/` 分隔。
        /// </param>
        /// <param name="mcpList">
        /// 该部门的 MCP 使用排行列表，按 `use_count` 降序，调用次数相同时按 `name` 升序。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsDepartmentMcpRanking(
            string? departmentId,
            string? departmentName,
            string? fullPath,
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? mcpList)
        {
            this.DepartmentId = departmentId;
            this.DepartmentName = departmentName;
            this.FullPath = fullPath;
            this.McpList = mcpList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsDepartmentMcpRanking" /> class.
        /// </summary>
        public StatisticsDepartmentMcpRanking()
        {
        }

    }
}