
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetExpertResponseData
    {
        /// <summary>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expertId")]
        public string? ExpertId { get; set; }

        /// <summary>
        /// Example: java-architect
        /// </summary>
        /// <example>java-architect</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Example: Java 架构师
        /// </summary>
        /// <example>Java 架构师</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayNameEn")]
        public string? DisplayNameEn { get; set; }

        /// <summary>
        /// Example: 架构师
        /// </summary>
        /// <example>架构师</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("professionZh")]
        public string? ProfessionZh { get; set; }

        /// <summary>
        /// Example: Architect
        /// </summary>
        /// <example>Architect</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("professionEn")]
        public string? ProfessionEn { get; set; }

        /// <summary>
        /// Example: java-arch-agent
        /// </summary>
        /// <example>java-arch-agent</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentName")]
        public string? AgentName { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// Example: enabled
        /// </summary>
        /// <example>enabled</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetExpertResponseDataStatusJsonConverter))]
        public global::WorkBuddy.Admin.GetExpertResponseDataStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledReason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        /// Example: java-architect.zip
        /// </summary>
        /// <example>java-architect.zip</example>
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
        /// Initializes a new instance of the <see cref="GetExpertResponseData" /> class.
        /// </summary>
        /// <param name="expertId">
        /// Example: ex-123
        /// </param>
        /// <param name="name">
        /// Example: java-architect
        /// </param>
        /// <param name="displayName">
        /// Example: Java 架构师
        /// </param>
        /// <param name="displayNameEn"></param>
        /// <param name="professionZh">
        /// Example: 架构师
        /// </param>
        /// <param name="professionEn">
        /// Example: Architect
        /// </param>
        /// <param name="agentName">
        /// Example: java-arch-agent
        /// </param>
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
        /// Example: java-architect.zip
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
        public GetExpertResponseData(
            string? expertId,
            string? name,
            string? displayName,
            string? displayNameEn,
            string? professionZh,
            string? professionEn,
            string? agentName,
            string? descriptionZh,
            string? descriptionEn,
            string? icon,
            long? customCategoryId,
            string? version,
            global::WorkBuddy.Admin.GetExpertResponseDataPublishStatus? publishStatus,
            global::WorkBuddy.Admin.GetExpertResponseDataStatus? status,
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
            this.ExpertId = expertId;
            this.Name = name;
            this.DisplayName = displayName;
            this.DisplayNameEn = displayNameEn;
            this.ProfessionZh = professionZh;
            this.ProfessionEn = professionEn;
            this.AgentName = agentName;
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
        /// Initializes a new instance of the <see cref="GetExpertResponseData" /> class.
        /// </summary>
        public GetExpertResponseData()
        {
        }

    }
}