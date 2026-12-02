
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchDeleteDepartmentsRequest
    {
        /// <summary>
        /// 待删除的部门 ID 列表，1 至 100 个。重复 ID 会自动去重。<br/>
        /// Example: [10001, 10002]
        /// </summary>
        /// <example>[10001, 10002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DepartmentIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeleteDepartmentsRequest" /> class.
        /// </summary>
        /// <param name="departmentIds">
        /// 待删除的部门 ID 列表，1 至 100 个。重复 ID 会自动去重。<br/>
        /// Example: [10001, 10002]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchDeleteDepartmentsRequest(
            global::System.Collections.Generic.IList<string> departmentIds)
        {
            this.DepartmentIds = departmentIds ?? throw new global::System.ArgumentNullException(nameof(departmentIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchDeleteDepartmentsRequest" /> class.
        /// </summary>
        public BatchDeleteDepartmentsRequest()
        {
        }

    }
}