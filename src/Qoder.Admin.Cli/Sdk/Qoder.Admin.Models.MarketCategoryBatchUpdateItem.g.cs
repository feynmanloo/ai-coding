
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 批量更新中的单个分类；name 与 sortOrder 至少提供一个。
    /// </summary>
    public sealed partial class MarketCategoryBatchUpdateItem
    {
        /// <summary>
        /// 分类ID，不得为 uncategorized。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// 非空，最多 128 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 排序值（int32）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortOrder")]
        public int? SortOrder { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketCategoryBatchUpdateItem" /> class.
        /// </summary>
        /// <param name="id">
        /// 分类ID，不得为 uncategorized。
        /// </param>
        /// <param name="name">
        /// 非空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="sortOrder">
        /// 排序值（int32）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketCategoryBatchUpdateItem(
            string id,
            string? name,
            int? sortOrder)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.SortOrder = sortOrder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketCategoryBatchUpdateItem" /> class.
        /// </summary>
        public MarketCategoryBatchUpdateItem()
        {
        }

    }
}