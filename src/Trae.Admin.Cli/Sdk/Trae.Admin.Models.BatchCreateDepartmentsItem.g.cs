
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchCreateDepartmentsItem
    {
        /// <summary>
        /// 新部门直属的父部门的 ID。传 `"0"` 或空字符串表示创建在企业根部门下。父部门必须在本次请求开始前已存在。<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_department_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ParentDepartmentId { get; set; }

        /// <summary>
        /// 新部门的名称。去除首尾空白后不能为空，最多 30 个 Unicode 字符，同一父部门下不可重复。<br/>
        /// Example: 研发一部
        /// </summary>
        /// <example>研发一部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsItem" /> class.
        /// </summary>
        /// <param name="parentDepartmentId">
        /// 新部门直属的父部门的 ID。传 `"0"` 或空字符串表示创建在企业根部门下。父部门必须在本次请求开始前已存在。<br/>
        /// Example: 0
        /// </param>
        /// <param name="name">
        /// 新部门的名称。去除首尾空白后不能为空，最多 30 个 Unicode 字符，同一父部门下不可重复。<br/>
        /// Example: 研发一部
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateDepartmentsItem(
            string parentDepartmentId,
            string name)
        {
            this.ParentDepartmentId = parentDepartmentId ?? throw new global::System.ArgumentNullException(nameof(parentDepartmentId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsItem" /> class.
        /// </summary>
        public BatchCreateDepartmentsItem()
        {
        }

    }
}