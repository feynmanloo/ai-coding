
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `name` 与 `parent_department_id` 至少传一个（条件必填）。
    /// </summary>
    public sealed partial class UpdateDepartmentRequest
    {
        /// <summary>
        /// 该部门的新名称。条件必填：与 `parent_department_id` 至少传一个。去除首尾空白后不能为空，最多 30 个 Unicode 字符。<br/>
        /// Example: 研发2部
        /// </summary>
        /// <example>研发2部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 该部门所属的新父部门的 ID。条件必填：与 `name` 至少传一个。`"0"` 或 `""` 表示移动到企业根部门下。不能把部门移动到自身或其子部门之下。<br/>
        /// Example: 10002
        /// </summary>
        /// <example>10002</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_department_id")]
        public string? ParentDepartmentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDepartmentRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 该部门的新名称。条件必填：与 `parent_department_id` 至少传一个。去除首尾空白后不能为空，最多 30 个 Unicode 字符。<br/>
        /// Example: 研发2部
        /// </param>
        /// <param name="parentDepartmentId">
        /// 该部门所属的新父部门的 ID。条件必填：与 `name` 至少传一个。`"0"` 或 `""` 表示移动到企业根部门下。不能把部门移动到自身或其子部门之下。<br/>
        /// Example: 10002
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateDepartmentRequest(
            string? name,
            string? parentDepartmentId)
        {
            this.Name = name;
            this.ParentDepartmentId = parentDepartmentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDepartmentRequest" /> class.
        /// </summary>
        public UpdateDepartmentRequest()
        {
        }

    }
}