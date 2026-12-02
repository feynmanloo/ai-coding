
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 企业内容（Plugin、Skill 或 Connector）。
    /// </summary>
    public sealed partial class MarketExtension
    {
        /// <summary>
        /// 内容ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 组织ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 集合ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("collectionId")]
        public string? CollectionId { get; set; }

        /// <summary>
        /// 内容类型。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketExtensionTypeJsonConverter))]
        public global::Qoder.Admin.MarketExtensionType? Type { get; set; }

        /// <summary>
        /// 名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 显示名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 内容版本（Connector 可能为空字符串）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 分类ID；未指定分类时为 null。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// 适用产品，从集合获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clients")]
        public global::System.Collections.Generic.IList<string>? Clients { get; set; }

        /// <summary>
        /// 内容状态，例如 active、archived。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distribution")]
        public global::Qoder.Admin.MarketDistribution? Distribution { get; set; }

        /// <summary>
        /// 包文件哈希；无包时可为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileHash")]
        public string? FileHash { get; set; }

        /// <summary>
        /// 包大小，单位字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileSize")]
        public long? FileSize { get; set; }

        /// <summary>
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::Qoder.Admin.MarketConnectorConfig? Config { get; set; }

        /// <summary>
        /// 仅 Connector 返回，更新元信息或下发策略时作为 expectedRevision 传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public long? Revision { get; set; }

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
        /// Initializes a new instance of the <see cref="MarketExtension" /> class.
        /// </summary>
        /// <param name="id">
        /// 内容ID。
        /// </param>
        /// <param name="organizationId">
        /// 组织ID。
        /// </param>
        /// <param name="collectionId">
        /// 集合ID。
        /// </param>
        /// <param name="type">
        /// 内容类型。
        /// </param>
        /// <param name="name">
        /// 名称。
        /// </param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="version">
        /// 内容版本（Connector 可能为空字符串）。
        /// </param>
        /// <param name="categoryId">
        /// 分类ID；未指定分类时为 null。
        /// </param>
        /// <param name="clients">
        /// 适用产品，从集合获取。
        /// </param>
        /// <param name="status">
        /// 内容状态，例如 active、archived。
        /// </param>
        /// <param name="distribution">
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </param>
        /// <param name="fileHash">
        /// 包文件哈希；无包时可为空。
        /// </param>
        /// <param name="fileSize">
        /// 包大小，单位字节。
        /// </param>
        /// <param name="config">
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </param>
        /// <param name="revision">
        /// 仅 Connector 返回，更新元信息或下发策略时作为 expectedRevision 传入。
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
        public MarketExtension(
            string? id,
            string? organizationId,
            string? collectionId,
            global::Qoder.Admin.MarketExtensionType? type,
            string? name,
            string? displayName,
            string? description,
            string? version,
            string? categoryId,
            global::System.Collections.Generic.IList<string>? clients,
            string? status,
            global::Qoder.Admin.MarketDistribution? distribution,
            string? fileHash,
            long? fileSize,
            global::Qoder.Admin.MarketConnectorConfig? config,
            long? revision,
            string? createdAt,
            string? updatedAt)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.CollectionId = collectionId;
            this.Type = type;
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.Version = version;
            this.CategoryId = categoryId;
            this.Clients = clients;
            this.Status = status;
            this.Distribution = distribution;
            this.FileHash = fileHash;
            this.FileSize = fileSize;
            this.Config = config;
            this.Revision = revision;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtension" /> class.
        /// </summary>
        public MarketExtension()
        {
        }

    }
}