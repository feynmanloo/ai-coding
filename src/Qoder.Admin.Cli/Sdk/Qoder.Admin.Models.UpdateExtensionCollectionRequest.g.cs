
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 至少提供一个字段；省略的字段保持原值。<br/>
    /// Example: {"displayName":"Engineering Skills"}
    /// </summary>
    public sealed partial class UpdateExtensionCollectionRequest
    {
        /// <summary>
        /// 非空，最多 128 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 最多 256 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 最多 2048 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 集合的市场可见范围。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        public global::Qoder.Admin.MarketVisibility? Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionCollectionRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 非空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="displayName">
        /// 最多 256 个 UTF-8 字节。
        /// </param>
        /// <param name="description">
        /// 最多 2048 个 UTF-8 字节。
        /// </param>
        /// <param name="visibility">
        /// 集合的市场可见范围。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateExtensionCollectionRequest(
            string? name,
            string? displayName,
            string? description,
            global::Qoder.Admin.MarketVisibility? visibility)
        {
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionCollectionRequest" /> class.
        /// </summary>
        public UpdateExtensionCollectionRequest()
        {
        }

    }
}