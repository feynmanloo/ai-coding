
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateSkillResponseData
    {
        /// <summary>
        /// Example: sk-123
        /// </summary>
        /// <example>sk-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillId")]
        public string? SkillId { get; set; }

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
        public global::WorkBuddy.Admin.UpdateSkillResponseDataZip? Zip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSkillResponseData" /> class.
        /// </summary>
        /// <param name="skillId">
        /// Example: sk-123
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
        public UpdateSkillResponseData(
            string? skillId,
            string? version,
            global::WorkBuddy.Admin.UpdateSkillResponseDataZip? zip)
        {
            this.SkillId = skillId;
            this.Version = version;
            this.Zip = zip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSkillResponseData" /> class.
        /// </summary>
        public UpdateSkillResponseData()
        {
        }

    }
}