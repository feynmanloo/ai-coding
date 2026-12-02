
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchUpdateExtensionCategoriesResponse
    {
        /// <summary>
        /// 更新后的分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categories")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCategory>? Categories { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateExtensionCategoriesResponse" /> class.
        /// </summary>
        /// <param name="categories">
        /// 更新后的分类。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchUpdateExtensionCategoriesResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCategory>? categories)
        {
            this.Categories = categories;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateExtensionCategoriesResponse" /> class.
        /// </summary>
        public BatchUpdateExtensionCategoriesResponse()
        {
        }

    }
}