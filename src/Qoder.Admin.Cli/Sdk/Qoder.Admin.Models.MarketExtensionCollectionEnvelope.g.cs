
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 包含单个集合的响应（创建/更新集合）。
    /// </summary>
    public sealed partial class MarketExtensionCollectionEnvelope
    {
        /// <summary>
        /// 企业集合。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("collection")]
        public global::Qoder.Admin.MarketExtensionCollection? Collection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCollectionEnvelope" /> class.
        /// </summary>
        /// <param name="collection">
        /// 企业集合。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionCollectionEnvelope(
            global::Qoder.Admin.MarketExtensionCollection? collection)
        {
            this.Collection = collection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionCollectionEnvelope" /> class.
        /// </summary>
        public MarketExtensionCollectionEnvelope()
        {
        }

    }
}