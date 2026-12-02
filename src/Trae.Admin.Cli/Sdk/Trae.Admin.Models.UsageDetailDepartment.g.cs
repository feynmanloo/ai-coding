
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 用量发生时成员的直属部门。
    /// </summary>
    public sealed partial class UsageDetailDepartment
    {
        /// <summary>
        /// 用量发生时成员直属部门的真实 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 部门名称（查询时的当前名称，随改名变化）。部门已删除时为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 部门的完整归属路径（查询时的当前路径，随移动变化）。部门已删除时为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDetailDepartment" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 用量发生时成员直属部门的真实 ID。
        /// </param>
        /// <param name="name">
        /// 部门名称（查询时的当前名称，随改名变化）。部门已删除时为空字符串。
        /// </param>
        /// <param name="fullPath">
        /// 部门的完整归属路径（查询时的当前路径，随移动变化）。部门已删除时为空字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageDetailDepartment(
            string? departmentId,
            string? name,
            string? fullPath)
        {
            this.DepartmentId = departmentId;
            this.Name = name;
            this.FullPath = fullPath;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDetailDepartment" /> class.
        /// </summary>
        public UsageDetailDepartment()
        {
        }

    }
}