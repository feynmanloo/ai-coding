
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员的直属部门信息。
    /// </summary>
    public sealed partial class UserDepartment
    {
        /// <summary>
        /// 直属部门的 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 直属部门的名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 直属部门的完整路径，各级部门名称以 `/` 分隔。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDepartment" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 直属部门的 ID。
        /// </param>
        /// <param name="name">
        /// 直属部门的名称。
        /// </param>
        /// <param name="fullPath">
        /// 直属部门的完整路径，各级部门名称以 `/` 分隔。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserDepartment(
            string? departmentId,
            string? name,
            string? fullPath)
        {
            this.DepartmentId = departmentId;
            this.Name = name;
            this.FullPath = fullPath;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDepartment" /> class.
        /// </summary>
        public UserDepartment()
        {
        }

    }
}