
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateExpertResponseData
    {
        /// <summary>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expertId")]
        public string? ExpertId { get; set; }

        /// <summary>
        /// Example: 1.1.0
        /// </summary>
        /// <example>1.1.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 仅当上传了新 package 时返回
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zip")]
        public global::WorkBuddy.Admin.UpdateExpertResponseDataZip? Zip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExpertResponseData" /> class.
        /// </summary>
        /// <param name="expertId">
        /// Example: ex-123
        /// </param>
        /// <param name="version">
        /// Example: 1.1.0
        /// </param>
        /// <param name="zip">
        /// 仅当上传了新 package 时返回
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateExpertResponseData(
            string? expertId,
            string? version,
            global::WorkBuddy.Admin.UpdateExpertResponseDataZip? zip)
        {
            this.ExpertId = expertId;
            this.Version = version;
            this.Zip = zip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExpertResponseData" /> class.
        /// </summary>
        public UpdateExpertResponseData()
        {
        }

    }
}