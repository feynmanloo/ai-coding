
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"name":"team-skills","displayName":"Team Skills","description":"Shared team skills","type":"skill","products":["qoder"],"visibility":{"scope":"all","targetGroupIds":[]}}
    /// </summary>
    public sealed partial class CreateExtensionCollectionRequest
    {
        /// <summary>
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 显示名称，最多 256 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 描述，最多 2048 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 集合类型；创建后不可修改。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.CreateExtensionCollectionRequestTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.CreateExtensionCollectionRequestType Type { get; set; }

        /// <summary>
        /// 适用产品，传 ["qoder"]；创建后不能通过本接口修改。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("products")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Products { get; set; }

        /// <summary>
        /// 集合的市场可见范围。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MarketVisibility Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionCollectionRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="type">
        /// 集合类型；创建后不可修改。
        /// </param>
        /// <param name="products">
        /// 适用产品，传 ["qoder"]；创建后不能通过本接口修改。
        /// </param>
        /// <param name="visibility">
        /// 集合的市场可见范围。
        /// </param>
        /// <param name="displayName">
        /// 显示名称，最多 256 个 UTF-8 字节。
        /// </param>
        /// <param name="description">
        /// 描述，最多 2048 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateExtensionCollectionRequest(
            string name,
            global::Qoder.Admin.CreateExtensionCollectionRequestType type,
            global::System.Collections.Generic.IList<string> products,
            global::Qoder.Admin.MarketVisibility visibility,
            string? displayName,
            string? description)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName;
            this.Description = description;
            this.Type = type;
            this.Products = products ?? throw new global::System.ArgumentNullException(nameof(products));
            this.Visibility = visibility ?? throw new global::System.ArgumentNullException(nameof(visibility));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionCollectionRequest" /> class.
        /// </summary>
        public CreateExtensionCollectionRequest()
        {
        }

    }
}