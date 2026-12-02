
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 包含单个内容的响应（发布、换包、更新元信息/下发策略、注册 Connector）。
    /// </summary>
    public sealed partial class MarketExtensionEnvelope
    {
        /// <summary>
        /// 企业内容（Plugin、Skill 或 Connector）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extension")]
        public global::Qoder.Admin.MarketExtension? Extension { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionEnvelope" /> class.
        /// </summary>
        /// <param name="extension">
        /// 企业内容（Plugin、Skill 或 Connector）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionEnvelope(
            global::Qoder.Admin.MarketExtension? extension)
        {
            this.Extension = extension;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionEnvelope" /> class.
        /// </summary>
        public MarketExtensionEnvelope()
        {
        }

    }
}