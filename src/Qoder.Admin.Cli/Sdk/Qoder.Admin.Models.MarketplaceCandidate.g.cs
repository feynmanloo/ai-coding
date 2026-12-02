
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 可导入的公共市场候选内容。
    /// </summary>
    public sealed partial class MarketplaceCandidate
    {
        /// <summary>
        /// 公共内容类型。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateSourceTypeJsonConverter))]
        public global::Qoder.Admin.MarketplaceCandidateSourceType? SourceType { get; set; }

        /// <summary>
        /// 公共市场内容ID，用于导入请求。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceId")]
        public string? SourceId { get; set; }

        /// <summary>
        /// 名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 显示名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 版本。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 可导入状态。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketplaceCandidateStatusJsonConverter))]
        public global::Qoder.Admin.MarketplaceCandidateStatus? Status { get; set; }

        /// <summary>
        /// 状态原因，例如 same_collection_name_conflict 或 other_collection_name_conflict；无原因时为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// 冲突的企业内容ID；无冲突时为 null。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("existingExtensionId")]
        public string? ExistingExtensionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketplaceCandidate" /> class.
        /// </summary>
        /// <param name="sourceType">
        /// 公共内容类型。
        /// </param>
        /// <param name="sourceId">
        /// 公共市场内容ID，用于导入请求。
        /// </param>
        /// <param name="name">
        /// 名称。
        /// </param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="version">
        /// 版本。
        /// </param>
        /// <param name="status">
        /// 可导入状态。
        /// </param>
        /// <param name="reason">
        /// 状态原因，例如 same_collection_name_conflict 或 other_collection_name_conflict；无原因时为空字符串。
        /// </param>
        /// <param name="existingExtensionId">
        /// 冲突的企业内容ID；无冲突时为 null。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketplaceCandidate(
            global::Qoder.Admin.MarketplaceCandidateSourceType? sourceType,
            string? sourceId,
            string? name,
            string? displayName,
            string? description,
            string? version,
            global::Qoder.Admin.MarketplaceCandidateStatus? status,
            string? reason,
            string? existingExtensionId)
        {
            this.SourceType = sourceType;
            this.SourceId = sourceId;
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.Version = version;
            this.Status = status;
            this.Reason = reason;
            this.ExistingExtensionId = existingExtensionId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketplaceCandidate" /> class.
        /// </summary>
        public MarketplaceCandidate()
        {
        }

    }
}