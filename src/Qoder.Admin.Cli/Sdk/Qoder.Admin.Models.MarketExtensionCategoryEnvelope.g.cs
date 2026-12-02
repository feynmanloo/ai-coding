
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 包含单个分类的响应（创建/更新分类）。
    /// </summary>
    public sealed partial class MarketExtensionCategoryEnvelope
    {
        /// <summary>
        /// 企业内容分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        public global::Qoder.Admin.MarketExtensionCategory? Category { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCategoryEnvelope" /> class.
        /// </summary>
        /// <param name="category">
        /// 企业内容分类。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionCategoryEnvelope(
            global::Qoder.Admin.MarketExtensionCategory? category)
        {
            this.Category = category;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCategoryEnvelope" /> class.
        /// </summary>
        public MarketExtensionCategoryEnvelope()
        {
        }

    }
}