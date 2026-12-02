
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"sourceType":"qoder_skill","sourceId":"82345678-1234-4234-8234-123456789abc","onConflict":"reject"}
    /// </summary>
    public sealed partial class ImportMarketplaceItemRequest
    {
        /// <summary>
        /// 公共内容类型。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestSourceTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.ImportMarketplaceItemRequestSourceType SourceType { get; set; }

        /// <summary>
        /// 候选列表返回的公共内容ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SourceId { get; set; }

        /// <summary>
        /// 企业分类ID，省略时不指定分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// 冲突处理方式；reject（默认）或 overwrite。<br/>
        /// Default Value: reject
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onConflict")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ImportMarketplaceItemRequestOnConflictJsonConverter))]
        public global::Qoder.Admin.ImportMarketplaceItemRequestOnConflict? OnConflict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportMarketplaceItemRequest" /> class.
        /// </summary>
        /// <param name="sourceType">
        /// 公共内容类型。
        /// </param>
        /// <param name="sourceId">
        /// 候选列表返回的公共内容ID。
        /// </param>
        /// <param name="categoryId">
        /// 企业分类ID，省略时不指定分类。
        /// </param>
        /// <param name="onConflict">
        /// 冲突处理方式；reject（默认）或 overwrite。<br/>
        /// Default Value: reject
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImportMarketplaceItemRequest(
            global::Qoder.Admin.ImportMarketplaceItemRequestSourceType sourceType,
            string sourceId,
            string? categoryId,
            global::Qoder.Admin.ImportMarketplaceItemRequestOnConflict? onConflict)
        {
            this.SourceType = sourceType;
            this.SourceId = sourceId ?? throw new global::System.ArgumentNullException(nameof(sourceId));
            this.CategoryId = categoryId;
            this.OnConflict = onConflict;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportMarketplaceItemRequest" /> class.
        /// </summary>
        public ImportMarketplaceItemRequest()
        {
        }

    }
}