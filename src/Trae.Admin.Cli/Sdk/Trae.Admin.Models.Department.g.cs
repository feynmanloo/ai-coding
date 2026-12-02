
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 部门信息。
    /// </summary>
    public sealed partial class Department
    {
        /// <summary>
        /// 部门 ID。<br/>
        /// Example: 20001
        /// </summary>
        /// <example>20001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 直属父部门的 ID。值为 `"0"` 表示企业根部门（根部门自身的父部门 ID 也为 `"0"`）。<br/>
        /// Example: 90001
        /// </summary>
        /// <example>90001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_department_id")]
        public string? ParentDepartmentId { get; set; }

        /// <summary>
        /// 部门名称。<br/>
        /// Example: 研发一部
        /// </summary>
        /// <example>研发一部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 部门的完整归属路径，各级部门名称以 `/` 分隔。<br/>
        /// Example: 示例企业/研发一部
        /// </summary>
        /// <example>示例企业/研发一部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// 部门的层级深度。根部门为 `0`。<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("depth")]
        public int? Depth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Department" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 部门 ID。<br/>
        /// Example: 20001
        /// </param>
        /// <param name="parentDepartmentId">
        /// 直属父部门的 ID。值为 `"0"` 表示企业根部门（根部门自身的父部门 ID 也为 `"0"`）。<br/>
        /// Example: 90001
        /// </param>
        /// <param name="name">
        /// 部门名称。<br/>
        /// Example: 研发一部
        /// </param>
        /// <param name="fullPath">
        /// 部门的完整归属路径，各级部门名称以 `/` 分隔。<br/>
        /// Example: 示例企业/研发一部
        /// </param>
        /// <param name="depth">
        /// 部门的层级深度。根部门为 `0`。<br/>
        /// Example: 1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Department(
            string? departmentId,
            string? parentDepartmentId,
            string? name,
            string? fullPath,
            int? depth)
        {
            this.DepartmentId = departmentId;
            this.ParentDepartmentId = parentDepartmentId;
            this.Name = name;
            this.FullPath = fullPath;
            this.Depth = depth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Department" /> class.
        /// </summary>
        public Department()
        {
        }

    }
}