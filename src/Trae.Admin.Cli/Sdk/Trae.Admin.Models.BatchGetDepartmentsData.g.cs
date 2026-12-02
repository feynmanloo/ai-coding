
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchGetDepartmentsData
    {
        /// <summary>
        /// 查询到的部门列表，按请求中的部门 ID 顺序返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.Department>? Items { get; set; }

        /// <summary>
        /// 未找到或不属于当前企业的部门的 ID（返回请求中传入的原始值）。<br/>
        /// Example: [99999]
        /// </summary>
        /// <example>[99999]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_found_department_ids")]
        public global::System.Collections.Generic.IList<string>? NotFoundDepartmentIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetDepartmentsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 查询到的部门列表，按请求中的部门 ID 顺序返回。
        /// </param>
        /// <param name="notFoundDepartmentIds">
        /// 未找到或不属于当前企业的部门的 ID（返回请求中传入的原始值）。<br/>
        /// Example: [99999]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchGetDepartmentsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.Department>? items,
            global::System.Collections.Generic.IList<string>? notFoundDepartmentIds)
        {
            this.Items = items;
            this.NotFoundDepartmentIds = notFoundDepartmentIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetDepartmentsData" /> class.
        /// </summary>
        public BatchGetDepartmentsData()
        {
        }

    }
}