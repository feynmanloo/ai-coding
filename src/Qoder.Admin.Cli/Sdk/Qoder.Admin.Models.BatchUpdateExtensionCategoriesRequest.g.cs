
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"items":[{"id":"52345678-1234-4234-8234-123456789abc","sortOrder":20}]}
    /// </summary>
    public sealed partial class BatchUpdateExtensionCategoriesRequest
    {
        /// <summary>
        /// 1–1000 项，ID 不得重复；只修改传入项。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qoder.Admin.MarketCategoryBatchUpdateItem> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateExtensionCategoriesRequest" /> class.
        /// </summary>
        /// <param name="items">
        /// 1–1000 项，ID 不得重复；只修改传入项。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchUpdateExtensionCategoriesRequest(
            global::System.Collections.Generic.IList<global::Qoder.Admin.MarketCategoryBatchUpdateItem> items)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateExtensionCategoriesRequest" /> class.
        /// </summary>
        public BatchUpdateExtensionCategoriesRequest()
        {
        }

    }
}