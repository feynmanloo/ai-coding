
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadSkillRequest
    {
        /// <summary>
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package")]
        public byte[]? Package { get; set; }

        /// <summary>
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("packagename")]
        public string? Packagename { get; set; }

        /// <summary>
        /// slug（ASCII kebab-case），max=64<br/>
        /// Example: frontend-design
        /// </summary>
        /// <example>frontend-design</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 企业内唯一展示名，max=30<br/>
        /// Example: 前端设计
        /// </summary>
        /// <example>前端设计</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// max=60<br/>
        /// Example: Frontend Design
        /// </summary>
        /// <example>Frontend Design</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayNameEn")]
        public string? DisplayNameEn { get; set; }

        /// <summary>
        /// max=500<br/>
        /// Example: 前端设计技能
        /// </summary>
        /// <example>前端设计技能</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("descriptionZh")]
        public string? DescriptionZh { get; set; }

        /// <summary>
        /// max=1000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("descriptionEn")]
        public string? DescriptionEn { get; set; }

        /// <summary>
        /// 缺省 letter:auto<br/>
        /// Example: letter:auto
        /// </summary>
        /// <example>letter:auto</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        /// 缺省 1.0.0<br/>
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UploadSkillRequestPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.UploadSkillRequestPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// draft 可空；published 必填且属当前企业<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public long? CategoryId { get; set; }

        /// <summary>
        /// 可选；传则与服务端实算 md5 比对，不符返回参数错误
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedMd5")]
        public string? ExpectedMd5 { get; set; }

        /// <summary>
        /// 可选；同上
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedSha256")]
        public string? ExpectedSha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadSkillRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// slug（ASCII kebab-case），max=64<br/>
        /// Example: frontend-design
        /// </param>
        /// <param name="displayName">
        /// 企业内唯一展示名，max=30<br/>
        /// Example: 前端设计
        /// </param>
        /// <param name="package">
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </param>
        /// <param name="packagename">
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </param>
        /// <param name="displayNameEn">
        /// max=60<br/>
        /// Example: Frontend Design
        /// </param>
        /// <param name="descriptionZh">
        /// max=500<br/>
        /// Example: 前端设计技能
        /// </param>
        /// <param name="descriptionEn">
        /// max=1000
        /// </param>
        /// <param name="icon">
        /// 缺省 letter:auto<br/>
        /// Example: letter:auto
        /// </param>
        /// <param name="version">
        /// 缺省 1.0.0<br/>
        /// Example: 1.0.0
        /// </param>
        /// <param name="publishStatus">
        /// 缺省 published<br/>
        /// Example: draft
        /// </param>
        /// <param name="categoryId">
        /// draft 可空；published 必填且属当前企业<br/>
        /// Example: 10
        /// </param>
        /// <param name="expectedMd5">
        /// 可选；传则与服务端实算 md5 比对，不符返回参数错误
        /// </param>
        /// <param name="expectedSha256">
        /// 可选；同上
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadSkillRequest(
            string name,
            string displayName,
            byte[]? package,
            string? packagename,
            string? displayNameEn,
            string? descriptionZh,
            string? descriptionEn,
            string? icon,
            string? version,
            global::WorkBuddy.Admin.UploadSkillRequestPublishStatus? publishStatus,
            long? categoryId,
            string? expectedMd5,
            string? expectedSha256)
        {
            this.Package = package;
            this.Packagename = packagename;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.DisplayNameEn = displayNameEn;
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
        /// Initializes a new instance of the <see cref="UploadSkillRequest" /> class.
        /// </summary>
        public UploadSkillRequest()
        {
        }

    }
}