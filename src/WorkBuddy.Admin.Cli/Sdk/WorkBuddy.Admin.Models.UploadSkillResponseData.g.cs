
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadSkillResponseData
    {
        /// <summary>
        /// Example: sk-123
        /// </summary>
        /// <example>sk-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillId")]
        public string? SkillId { get; set; }

        /// <summary>
        /// Example: custom
        /// </summary>
        /// <example>custom</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// Example: draft
        /// </summary>
        /// <example>draft</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        public string? PublishStatus { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibilitySaved")]
        public bool? VisibilitySaved { get; set; }

        /// <summary>
        /// 仅当上传了 package 时返回
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zip")]
        public global::WorkBuddy.Admin.UploadSkillResponseDataZip? Zip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadSkillResponseData" /> class.
        /// </summary>
        /// <param name="skillId">
        /// Example: sk-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="publishStatus">
        /// Example: draft
        /// </param>
        /// <param name="visibilitySaved">
        /// Example: true
        /// </param>
        /// <param name="zip">
        /// 仅当上传了 package 时返回
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadSkillResponseData(
            string? skillId,
            string? source,
            string? publishStatus,
            bool? visibilitySaved,
            global::WorkBuddy.Admin.UploadSkillResponseDataZip? zip)
        {
            this.SkillId = skillId;
            this.Source = source;
            this.PublishStatus = publishStatus;
            this.VisibilitySaved = visibilitySaved;
            this.Zip = zip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadSkillResponseData" /> class.
        /// </summary>
        public UploadSkillResponseData()
        {
        }

    }
}