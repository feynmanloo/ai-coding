
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetSkillResponseData
    {
        /// <summary>
        /// Example: sk-123
        /// </summary>
        /// <example>sk-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillId")]
        public string? SkillId { get; set; }

        /// <summary>
        /// Example: frontend-design
        /// </summary>
        /// <example>frontend-design</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Example: 前端设计
        /// </summary>
        /// <example>前端设计</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayNameEn")]
        public string? DisplayNameEn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("descriptionZh")]
        public string? DescriptionZh { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("descriptionEn")]
        public string? DescriptionEn { get; set; }

        /// <summary>
        /// Example: letter:auto
        /// </summary>
        /// <example>letter:auto</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("customCategoryId")]
        public long? CustomCategoryId { get; set; }

        /// <summary>
        /// Example: 1.0.0
        /// </summary>
        /// <example>1.0.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Example: published
        /// </summary>
        /// <example>published</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// Example: enabled
        /// </summary>
        /// <example>enabled</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetSkillResponseDataStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetSkillResponseDataStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledReason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        /// 仅 basename，不暴露完整对象路径<br/>
        /// Example: frontend-design.zip
        /// </summary>
        /// <example>frontend-design.zip</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("zipFileName")]
        public string? ZipFileName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zipMd5")]
        public string? ZipMd5 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zipSha256")]
        public string? ZipSha256 { get; set; }

        /// <summary>
        /// Example: 10240
        /// </summary>
        /// <example>10240</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("zipSizeBytes")]
        public long? ZipSizeBytes { get; set; }

        /// <summary>
        /// Example: ops
        /// </summary>
        /// <example>ops</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("creatorName")]
        public string? CreatorName { get; set; }

        /// <summary>
        /// Example: ops
        /// </summary>
        /// <example>ops</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedBy")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Example: 2026-06-26T07:00:00Z
        /// </summary>
        /// <example>2026-06-26T07:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Example: 2026-06-26T07:00:00Z
        /// </summary>
        /// <example>2026-06-26T07:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSkillResponseData" /> class.
        /// </summary>
        /// <param name="skillId">
        /// Example: sk-123
        /// </param>
        /// <param name="name">
        /// Example: frontend-design
        /// </param>
        /// <param name="displayName">
        /// Example: 前端设计
        /// </param>
        /// <param name="displayNameEn"></param>
        /// <param name="descriptionZh"></param>
        /// <param name="descriptionEn"></param>
        /// <param name="icon">
        /// Example: letter:auto
        /// </param>
        /// <param name="customCategoryId">
        /// Example: 10
        /// </param>
        /// <param name="version">
        /// Example: 1.0.0
        /// </param>
        /// <param name="publishStatus">
        /// Example: published
        /// </param>
        /// <param name="status">
        /// Example: enabled
        /// </param>
        /// <param name="disabledReason"></param>
        /// <param name="zipFileName">
        /// 仅 basename，不暴露完整对象路径<br/>
        /// Example: frontend-design.zip
        /// </param>
        /// <param name="zipMd5"></param>
        /// <param name="zipSha256"></param>
        /// <param name="zipSizeBytes">
        /// Example: 10240
        /// </param>
        /// <param name="creatorName">
        /// Example: ops
        /// </param>
        /// <param name="updatedBy">
        /// Example: ops
        /// </param>
        /// <param name="createdAt">
        /// Example: 2026-06-26T07:00:00Z
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-06-26T07:00:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSkillResponseData(
            string? skillId,
            string? name,
            string? displayName,
            string? displayNameEn,
            string? descriptionZh,
            string? descriptionEn,
            string? icon,
            long? customCategoryId,
            string? version,
            global::WorkBuddy.Admin.GetSkillResponseDataPublishStatus? publishStatus,
            global::WorkBuddy.Admin.GetSkillResponseDataStatus? status,
            string? disabledReason,
            string? zipFileName,
            string? zipMd5,
            string? zipSha256,
            long? zipSizeBytes,
            string? creatorName,
            string? updatedBy,
            string? createdAt,
            string? updatedAt)
        {
            this.SkillId = skillId;
            this.Name = name;
            this.DisplayName = displayName;
            this.DisplayNameEn = displayNameEn;
            this.DescriptionZh = descriptionZh;
            this.DescriptionEn = descriptionEn;
            this.Icon = icon;
            this.CustomCategoryId = customCategoryId;
            this.Version = version;
            this.PublishStatus = publishStatus;
            this.Status = status;
            this.DisabledReason = disabledReason;
            this.ZipFileName = zipFileName;
            this.ZipMd5 = zipMd5;
            this.ZipSha256 = zipSha256;
            this.ZipSizeBytes = zipSizeBytes;
            this.CreatorName = creatorName;
            this.UpdatedBy = updatedBy;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSkillResponseData" /> class.
        /// </summary>
        public GetSkillResponseData()
        {
        }

    }
}