
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateSkillRequest
    {
        /// <summary>
        /// 新技能包 zip（可选；传则替换）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package")]
        public byte[]? Package { get; set; }

        /// <summary>
        /// 新技能包 zip（可选；传则替换）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("packagename")]
        public string? Packagename { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// 禁用时须同时传 disabledReason
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UpdateSkillRequestStatusJsonConverter))]
        public global::WorkBuddy.Admin.UpdateSkillRequestStatus? Status { get; set; }

        /// <summary>
        /// 只能与 status 一起 patch
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledReason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        ///
        /// </summary>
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
        /// Initializes a new instance of the <see cref="UpdateSkillRequest" /> class.
        /// </summary>
        /// <param name="package">
        /// 新技能包 zip（可选；传则替换）
        /// </param>
        /// <param name="packagename">
        /// 新技能包 zip（可选；传则替换）
        /// </param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        /// <param name="displayNameEn"></param>
        /// <param name="descriptionZh"></param>
        /// <param name="descriptionEn"></param>
        /// <param name="icon"></param>
        /// <param name="version"></param>
        /// <param name="publishStatus"></param>
        /// <param name="status">
        /// 禁用时须同时传 disabledReason
        /// </param>
        /// <param name="disabledReason">
        /// 只能与 status 一起 patch
        /// </param>
        /// <param name="categoryId"></param>
        /// <param name="expectedMd5"></param>
        /// <param name="expectedSha256"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateSkillRequest(
            byte[]? package,
            string? packagename,
            string? name,
            string? displayName,
            string? displayNameEn,
            string? descriptionZh,
            string? descriptionEn,
            string? icon,
            string? version,
            global::WorkBuddy.Admin.UpdateSkillRequestPublishStatus? publishStatus,
            global::WorkBuddy.Admin.UpdateSkillRequestStatus? status,
            string? disabledReason,
            long? categoryId,
            string? expectedMd5,
            string? expectedSha256)
        {
            this.Package = package;
            this.Packagename = packagename;
            this.Name = name;
            this.DisplayName = displayName;
            this.DisplayNameEn = displayNameEn;
            this.DescriptionZh = descriptionZh;
            this.DescriptionEn = descriptionEn;
            this.Icon = icon;
            this.Version = version;
            this.PublishStatus = publishStatus;
            this.Status = status;
            this.DisabledReason = disabledReason;
            this.CategoryId = categoryId;
            this.ExpectedMd5 = expectedMd5;
            this.ExpectedSha256 = expectedSha256;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSkillRequest" /> class.
        /// </summary>
        public UpdateSkillRequest()
        {
        }

    }
}