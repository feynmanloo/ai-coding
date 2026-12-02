
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 部门维度的模型用量汇总。
    /// </summary>
    public sealed partial class UsageDepartmentModelUsageItem
    {
        /// <summary>
        /// 部门的 ID，以十进制字符串返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 部门的名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_name")]
        public string? DepartmentName { get; set; }

        /// <summary>
        /// 部门的完整路径，各级部门名称以 `/` 分隔。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// 部门的用量信息，按模型汇总。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_usage")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageModelUsage>? ModelUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDepartmentModelUsageItem" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 部门的 ID，以十进制字符串返回。
        /// </param>
        /// <param name="departmentName">
        /// 部门的名称。
        /// </param>
        /// <param name="fullPath">
        /// 部门的完整路径，各级部门名称以 `/` 分隔。
        /// </param>
        /// <param name="modelUsage">
        /// 部门的用量信息，按模型汇总。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageDepartmentModelUsageItem(
            string? departmentId,
            string? departmentName,
            string? fullPath,
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageModelUsage>? modelUsage)
        {
            this.DepartmentId = departmentId;
            this.DepartmentName = departmentName;
            this.FullPath = fullPath;
            this.ModelUsage = modelUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDepartmentModelUsageItem" /> class.
        /// </summary>
        public UsageDepartmentModelUsageItem()
        {
        }

    }
}