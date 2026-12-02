
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsageDepartmentQuotaResponse2
    {
        /// <summary>
        /// 调整结果
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 调整结果
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageDepartmentQuotaResponse2(
            global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaResponse2" /> class.
        /// </summary>
        public UpdateUsageDepartmentQuotaResponse2()
        {
        }

    }
}