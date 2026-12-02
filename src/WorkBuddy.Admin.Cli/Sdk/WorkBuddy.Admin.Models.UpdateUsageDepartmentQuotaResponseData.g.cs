
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 调整结果
    /// </summary>
    public sealed partial class UpdateUsageDepartmentQuotaResponseData
    {
        /// <summary>
        /// 实际影响的用户数（0 表示部门不存在或部门下无成员）<br/>
        /// Example: 15
        /// </summary>
        /// <example>15</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("affectedCount")]
        public int? AffectedCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaResponseData" /> class.
        /// </summary>
        /// <param name="affectedCount">
        /// 实际影响的用户数（0 表示部门不存在或部门下无成员）<br/>
        /// Example: 15
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageDepartmentQuotaResponseData(
            int? affectedCount)
        {
            this.AffectedCount = affectedCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaResponseData" /> class.
        /// </summary>
        public UpdateUsageDepartmentQuotaResponseData()
        {
        }

    }
}