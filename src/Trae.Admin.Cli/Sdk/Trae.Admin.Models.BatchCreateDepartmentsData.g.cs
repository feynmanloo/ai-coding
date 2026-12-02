
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 逐项结果。顶层 `code=0` 不代表所有项均成功，需检查 `failed_items`。
    /// </summary>
    public sealed partial class BatchCreateDepartmentsData
    {
        /// <summary>
        /// 创建成功的部门数量。<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_count")]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// 创建成功的条目。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchCreateSuccessItem>? SuccessItems { get; set; }

        /// <summary>
        /// 创建失败的条目。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchFailedItem>? FailedItems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsData" /> class.
        /// </summary>
        /// <param name="successCount">
        /// 创建成功的部门数量。<br/>
        /// Example: 1
        /// </param>
        /// <param name="successItems">
        /// 创建成功的条目。
        /// </param>
        /// <param name="failedItems">
        /// 创建失败的条目。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateDepartmentsData(
            int? successCount,
            global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchCreateSuccessItem>? successItems,
            global::System.Collections.Generic.IList<global::Trae.Admin.DepartmentBatchFailedItem>? failedItems)
        {
            this.SuccessCount = successCount;
            this.SuccessItems = successItems;
            this.FailedItems = failedItems;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsData" /> class.
        /// </summary>
        public BatchCreateDepartmentsData()
        {
        }

    }
}