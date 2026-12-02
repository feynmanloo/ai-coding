
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"name":"docs","displayName":"Docs","config":{"servers":[{"name":"docs","protocol":"streamable_http","url":"https://example.com/mcp"}]}}
    /// </summary>
    public sealed partial class CreateConnectorInCollectionRequest
    {
        /// <summary>
        /// 连接器程序标识，最多 128 个 UTF-8 字节；仅支持小写字母、数字，以及分隔这些字符段的单个连字符（例如 docs-search），不允许开头、结尾或连续的连字符。展示名称使用 displayName。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 显示名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// 描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 企业分类ID，省略时不指定分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MarketConnectorConfig Config { get; set; }

        /// <summary>
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distribution")]
        public global::Qoder.Admin.MarketDistribution? Distribution { get; set; }

        /// <summary>
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeNote")]
        public string? ChangeNote { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorInCollectionRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 连接器程序标识，最多 128 个 UTF-8 字节；仅支持小写字母、数字，以及分隔这些字符段的单个连字符（例如 docs-search），不允许开头、结尾或连续的连字符。展示名称使用 displayName。
        /// </param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="config">
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="categoryId">
        /// 企业分类ID，省略时不指定分类。
        /// </param>
        /// <param name="distribution">
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateConnectorInCollectionRequest(
            string name,
            string displayName,
            global::Qoder.Admin.MarketConnectorConfig config,
            string? description,
            string? categoryId,
            global::Qoder.Admin.MarketDistribution? distribution,
            string? changeNote)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Description = description;
            this.CategoryId = categoryId;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.Distribution = distribution;
            this.ChangeNote = changeNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorInCollectionRequest" /> class.
        /// </summary>
        public CreateConnectorInCollectionRequest()
        {
        }

    }
}