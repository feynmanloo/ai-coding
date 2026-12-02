
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadExpertRequest
    {
        /// <summary>
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package")]
        public byte[]? Package { get; set; }

        /// <summary>
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("packagename")]
        public string? Packagename { get; set; }

        /// <summary>
        /// slug，max=64<br/>
        /// Example: java-architect
        /// </summary>
        /// <example>java-architect</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 企业内唯一展示名，max=30<br/>
        /// Example: Java 架构师
        /// </summary>
        /// <example>Java 架构师</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// max=60
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayNameEn")]
        public string? DisplayNameEn { get; set; }

        /// <summary>
        /// 中文职业<br/>
        /// Example: 架构师
        /// </summary>
        /// <example>架构师</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("professionZh")]
        public string? ProfessionZh { get; set; }

        /// <summary>
        /// 英文职业<br/>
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
        /// max=500
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("descriptionZh")]
        public string? DescriptionZh { get; set; }

        /// <summary>
        /// max=1000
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
        /// Example: 1.0.0
        /// </summary>
        /// <example>1.0.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 缺省 published<br/>
        /// Example: draft
        /// </summary>
        /// <example>draft</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UploadExpertRequestPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.UploadExpertRequestPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// draft 可空；published 必填<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public long? CategoryId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedMd5")]
        public string? ExpectedMd5 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedSha256")]
        public string? ExpectedSha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// slug，max=64<br/>
        /// Example: java-architect
        /// </param>
        /// <param name="displayName">
        /// 企业内唯一展示名，max=30<br/>
        /// Example: Java 架构师
        /// </param>
        /// <param name="package">
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </param>
        /// <param name="packagename">
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </param>
        /// <param name="displayNameEn">
        /// max=60
        /// </param>
        /// <param name="professionZh">
        /// 中文职业<br/>
        /// Example: 架构师
        /// </param>
        /// <param name="professionEn">
        /// 英文职业<br/>
        /// Example: Architect
        /// </param>
        /// <param name="agentName">
        /// Example: java-arch-agent
        /// </param>
        /// <param name="descriptionZh">
        /// max=500
        /// </param>
        /// <param name="descriptionEn">
        /// max=1000
        /// </param>
        /// <param name="icon">
        /// Example: letter:auto
        /// </param>
        /// <param name="version">
        /// Example: 1.0.0
        /// </param>
        /// <param name="publishStatus">
        /// 缺省 published<br/>
        /// Example: draft
        /// </param>
        /// <param name="categoryId">
        /// draft 可空；published 必填<br/>
        /// Example: 10
        /// </param>
        /// <param name="expectedMd5"></param>
        /// <param name="expectedSha256"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadExpertRequest(
            string name,
            string displayName,
            byte[]? package,
            string? packagename,
            string? displayNameEn,
            string? professionZh,
            string? professionEn,
            string? agentName,
            string? descriptionZh,
            string? descriptionEn,
            string? icon,
            string? version,
            global::WorkBuddy.Admin.UploadExpertRequestPublishStatus? publishStatus,
            long? categoryId,
            string? expectedMd5,
            string? expectedSha256)
        {
            this.Package = package;
            this.Packagename = packagename;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.DisplayNameEn = displayNameEn;
            this.ProfessionZh = professionZh;
            this.ProfessionEn = professionEn;
            this.AgentName = agentName;
            this.DescriptionZh = descriptionZh;
            this.DescriptionEn = descriptionEn;
            this.Icon = icon;
            this.Version = version;
            this.PublishStatus = publishStatus;
            this.CategoryId = categoryId;
            this.ExpectedMd5 = expectedMd5;
            this.ExpectedSha256 = expectedSha256;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertRequest" /> class.
        /// </summary>
        public UploadExpertRequest()
        {
        }

    }
}