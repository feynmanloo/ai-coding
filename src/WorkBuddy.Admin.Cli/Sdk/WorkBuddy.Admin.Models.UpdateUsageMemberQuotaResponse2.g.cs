
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsageMemberQuotaResponse2
    {
        /// <summary>
        /// 调整结果
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 调整结果
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageMemberQuotaResponse2(
            global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaResponse2" /> class.
        /// </summary>
        public UpdateUsageMemberQuotaResponse2()
        {
        }

    }
}