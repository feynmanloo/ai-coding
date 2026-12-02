
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DepartmentBatchCreateSuccessItem
    {
        /// <summary>
        /// 该项在请求 `departments` 数组中的下标，从 0 开始。<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 创建成功的新部门的 ID。<br/>
        /// Example: 30001
        /// </summary>
        /// <example>30001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentBatchCreateSuccessItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 该项在请求 `departments` 数组中的下标，从 0 开始。<br/>
        /// Example: 0
        /// </param>
        /// <param name="departmentId">
        /// 创建成功的新部门的 ID。<br/>
        /// Example: 30001
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DepartmentBatchCreateSuccessItem(
            int? index,
            string? departmentId)
        {
            this.Index = index;
            this.DepartmentId = departmentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentBatchCreateSuccessItem" /> class.
        /// </summary>
        public DepartmentBatchCreateSuccessItem()
        {
        }

    }
}