
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDepartmentRequest
    {
        /// <summary>
        /// 父部门的 ID。省略、传 `"0"` 或空字符串表示直接在企业根部门下创建新部门。<br/>
        /// Example: 10001
        /// </summary>
        /// <example>10001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_department_id")]
        public string? ParentDepartmentId { get; set; }

        /// <summary>
        /// 子部门名称。去除首尾空白后非空，最多 30 个 Unicode 字符；同一父部门下名称不能重复。<br/>
        /// Example: AI 组
        /// </summary>
        /// <example>AI 组</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepartmentRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 子部门名称。去除首尾空白后非空，最多 30 个 Unicode 字符；同一父部门下名称不能重复。<br/>
        /// Example: AI 组
        /// </param>
        /// <param name="parentDepartmentId">
        /// 父部门的 ID。省略、传 `"0"` 或空字符串表示直接在企业根部门下创建新部门。<br/>
        /// Example: 10001
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDepartmentRequest(
            string name,
            string? parentDepartmentId)
        {
            this.ParentDepartmentId = parentDepartmentId;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepartmentRequest" /> class.
        /// </summary>
        public CreateDepartmentRequest()
        {
        }

    }
}