
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 企业内容分类。
    /// </summary>
    public sealed partial class MarketExtensionCategory
    {
        /// <summary>
        /// 分类ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 组织ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 分类名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 排序值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortOrder")]
        public int? SortOrder { get; set; }

        /// <summary>
        /// 引用该分类的内容数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usageCount")]
        public int? UsageCount { get; set; }

        /// <summary>
        /// 是否系统分类；uncategorized 不可修改或删除。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isSystem")]
        public bool? IsSystem { get; set; }

        /// <summary>
        /// 创建时间，RFC3339 格式；未提供时可能为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间，RFC3339 格式；未提供时可能为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCategory" /> class.
        /// </summary>
        /// <param name="id">
        /// 分类ID。
        /// </param>
        /// <param name="organizationId">
        /// 组织ID。
        /// </param>
        /// <param name="name">
        /// 分类名称。
        /// </param>
        /// <param name="sortOrder">
        /// 排序值。
        /// </param>
        /// <param name="usageCount">
        /// 引用该分类的内容数量。
        /// </param>
        /// <param name="isSystem">
        /// 是否系统分类；uncategorized 不可修改或删除。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，RFC3339 格式；未提供时可能为空字符串。
        /// </param>
        /// <param name="updatedAt">
        /// 更新时间，RFC3339 格式；未提供时可能为空字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionCategory(
            string? id,
            string? organizationId,
            string? name,
            int? sortOrder,
            int? usageCount,
            bool? isSystem,
            string? createdAt,
            string? updatedAt)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.Name = name;
            this.SortOrder = sortOrder;
            this.UsageCount = usageCount;
            this.IsSystem = isSystem;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCategory" /> class.
        /// </summary>
        public MarketExtensionCategory()
        {
        }

    }
}