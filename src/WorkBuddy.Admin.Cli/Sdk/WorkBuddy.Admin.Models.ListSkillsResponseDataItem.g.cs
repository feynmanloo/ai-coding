
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSkillsResponseDataItem
    {
        /// <summary>
        /// 原始 skill_id（与 admin 一致，无 source 前缀）<br/>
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemSourceJsonConverter))]
        public global::WorkBuddy.Admin.ListSkillsResponseDataItemSource? Source { get; set; }

        /// <summary>
        /// 原始标识（去掉 source 前缀）<br/>
        /// Example: sk-123
        /// </summary>
        /// <example>sk-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("itemRef")]
        public string? ItemRef { get; set; }

        /// <summary>
        /// slug 标识<br/>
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
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// Example: 研发
        /// </summary>
        /// <example>研发</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryName")]
        public string? CategoryName { get; set; }

        /// <summary>
        /// Example: published
        /// </summary>
        /// <example>published</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListSkillsResponseDataItemPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus? PublishStatus { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledReason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibilitySummary")]
        public global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummary? VisibilitySummary { get; set; }

        /// <summary>
        /// Example: 2026-06-26T07:00:00Z
        /// </summary>
        /// <example>2026-06-26T07:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Example: ops
        /// </summary>
        /// <example>ops</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedBy")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSkillsResponseDataItem" /> class.
        /// </summary>
        /// <param name="skillId">
        /// 原始 skill_id（与 admin 一致，无 source 前缀）<br/>
        /// Example: sk-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="itemRef">
        /// 原始标识（去掉 source 前缀）<br/>
        /// Example: sk-123
        /// </param>
        /// <param name="name">
        /// slug 标识<br/>
        /// Example: frontend-design
        /// </param>
        /// <param name="displayName">
        /// Example: 前端设计
        /// </param>
        /// <param name="icon">
        /// Example: letter:auto
        /// </param>
        /// <param name="version">
        /// Example: 1.0.0
        /// </param>
        /// <param name="categoryId">
        /// Example: 10
        /// </param>
        /// <param name="categoryName">
        /// Example: 研发
        /// </param>
        /// <param name="publishStatus">
        /// Example: published
        /// </param>
        /// <param name="enabled">
        /// Example: true
        /// </param>
        /// <param name="disabledReason"></param>
        /// <param name="visibilitySummary"></param>
        /// <param name="updatedAt">
        /// Example: 2026-06-26T07:00:00Z
        /// </param>
        /// <param name="updatedBy">
        /// Example: ops
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSkillsResponseDataItem(
            string? skillId,
            global::WorkBuddy.Admin.ListSkillsResponseDataItemSource? source,
            string? itemRef,
            string? name,
            string? displayName,
            string? icon,
            string? version,
            string? categoryId,
            string? categoryName,
            global::WorkBuddy.Admin.ListSkillsResponseDataItemPublishStatus? publishStatus,
            bool? enabled,
            string? disabledReason,
            global::WorkBuddy.Admin.ListSkillsResponseDataItemVisibilitySummary? visibilitySummary,
            string? updatedAt,
            string? updatedBy)
        {
            this.SkillId = skillId;
            this.Source = source;
            this.ItemRef = itemRef;
            this.Name = name;
            this.DisplayName = displayName;
            this.Icon = icon;
            this.Version = version;
            this.CategoryId = categoryId;
            this.CategoryName = categoryName;
            this.PublishStatus = publishStatus;
            this.Enabled = enabled;
            this.DisabledReason = disabledReason;
            this.VisibilitySummary = visibilitySummary;
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSkillsResponseDataItem" /> class.
        /// </summary>
        public ListSkillsResponseDataItem()
        {
        }

    }
}