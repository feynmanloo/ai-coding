
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 企业集合。
    /// </summary>
    public sealed partial class MarketExtensionCollection
    {
        /// <summary>
        /// 集合ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 所属组织ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 集合名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 显示名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 集合描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 集合类型；创建后不可修改。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketExtensionCollectionTypeJsonConverter))]
        public global::Qoder.Admin.MarketExtensionCollectionType? Type { get; set; }

        /// <summary>
        /// 适用产品，例如 ["qoder"]。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("products")]
        public global::System.Collections.Generic.IList<string>? Products { get; set; }

        /// <summary>
        /// 集合的市场可见范围。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        public global::Qoder.Admin.MarketVisibility? Visibility { get; set; }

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
        /// Initializes a new instance of the <see cref="MarketExtensionCollection" /> class.
        /// </summary>
        /// <param name="id">
        /// 集合ID。
        /// </param>
        /// <param name="organizationId">
        /// 所属组织ID。
        /// </param>
        /// <param name="name">
        /// 集合名称。
        /// </param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 集合描述。
        /// </param>
        /// <param name="type">
        /// 集合类型；创建后不可修改。
        /// </param>
        /// <param name="products">
        /// 适用产品，例如 ["qoder"]。
        /// </param>
        /// <param name="visibility">
        /// 集合的市场可见范围。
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
        public MarketExtensionCollection(
            string? id,
            string? organizationId,
            string? name,
            string? displayName,
            string? description,
            global::Qoder.Admin.MarketExtensionCollectionType? type,
            global::System.Collections.Generic.IList<string>? products,
            global::Qoder.Admin.MarketVisibility? visibility,
            string? createdAt,
            string? updatedAt)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.Type = type;
            this.Products = products;
            this.Visibility = visibility;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCollection" /> class.
        /// </summary>
        public MarketExtensionCollection()
        {
        }

    }
}