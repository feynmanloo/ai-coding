
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 部门详情，可能为 null
    /// </summary>
    public sealed partial class QueryUsageMemberDetailResponseDataItemDepartmentInfo
    {
        /// <summary>
        /// Example: dept-001
        /// </summary>
        /// <example>dept-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentId")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// Example: 研发中心
        /// </summary>
        /// <example>研发中心</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentName")]
        public string? DepartmentName { get; set; }

        /// <summary>
        /// Example: 研发中心
        /// </summary>
        /// <example>研发中心</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Example: 总公司/研发中心
        /// </summary>
        /// <example>总公司/研发中心</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fullPath")]
        public string? FullPath { get; set; }

        /// <summary>
        /// Example: dept-root
        /// </summary>
        /// <example>dept-root</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parentId")]
        public string? ParentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseDataItemDepartmentInfo" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// Example: dept-001
        /// </param>
        /// <param name="departmentName">
        /// Example: 研发中心
        /// </param>
        /// <param name="displayName">
        /// Example: 研发中心
        /// </param>
        /// <param name="fullPath">
        /// Example: 总公司/研发中心
        /// </param>
        /// <param name="parentId">
        /// Example: dept-root
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberDetailResponseDataItemDepartmentInfo(
            string? departmentId,
            string? departmentName,
            string? displayName,
            string? fullPath,
            string? parentId)
        {
            this.DepartmentId = departmentId;
            this.DepartmentName = departmentName;
            this.DisplayName = displayName;
            this.FullPath = fullPath;
            this.ParentId = parentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseDataItemDepartmentInfo" /> class.
        /// </summary>
        public QueryUsageMemberDetailResponseDataItemDepartmentInfo()
        {
        }

    }
}