
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListExpertsResponseDataItem
    {
        /// <summary>
        /// 原始 expert_id（与 admin 一致，无 source 前缀）<br/>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expertId")]
        public string? ExpertId { get; set; }

        /// <summary>
        /// Example: custom
        /// </summary>
        /// <example>custom</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemSourceJsonConverter))]
        public global::WorkBuddy.Admin.ListExpertsResponseDataItemSource? Source { get; set; }

        /// <summary>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("itemRef")]
        public string? ItemRef { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemPublishStatusJsonConverter))]
        public global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus? PublishStatus { get; set; }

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
        public global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummary? VisibilitySummary { get; set; }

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
        /// Initializes a new instance of the <see cref="ListExpertsResponseDataItem" /> class.
        /// </summary>
        /// <param name="expertId">
        /// 原始 expert_id（与 admin 一致，无 source 前缀）<br/>
        /// Example: ex-123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="itemRef">
        /// Example: ex-123
        /// </param>
        /// <param name="name">
        /// Example: java-architect
        /// </param>
        /// <param name="displayName">
        /// Example: Java 架构师
        /// </param>
        /// <param name="professionZh">
        /// Example: 架构师
        /// </param>
        /// <param name="professionEn">
        /// Example: Architect
        /// </param>
        /// <param name="agentName">
        /// Example: java-arch-agent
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
        public ListExpertsResponseDataItem(
            string? expertId,
            global::WorkBuddy.Admin.ListExpertsResponseDataItemSource? source,
            string? itemRef,
            string? name,
            string? displayName,
            string? professionZh,
            string? professionEn,
            string? agentName,
            string? icon,
            string? version,
            string? categoryId,
            string? categoryName,
            global::WorkBuddy.Admin.ListExpertsResponseDataItemPublishStatus? publishStatus,
            bool? enabled,
            string? disabledReason,
            global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummary? visibilitySummary,
            string? updatedAt,
            string? updatedBy)
        {
            this.ExpertId = expertId;
            this.Source = source;
            this.ItemRef = itemRef;
            this.Name = name;
            this.DisplayName = displayName;
            this.ProfessionZh = professionZh;
            this.ProfessionEn = professionEn;
            this.AgentName = agentName;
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
        /// Initializes a new instance of the <see cref="ListExpertsResponseDataItem" /> class.
        /// </summary>
        public ListExpertsResponseDataItem()
        {
        }

    }
}