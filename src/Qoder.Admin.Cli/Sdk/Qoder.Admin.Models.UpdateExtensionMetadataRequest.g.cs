
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 至少提供 displayName、description、categoryId 或 config 之一。<br/>
    /// Example: {"description":"Updated review instructions"}
    /// </summary>
    public sealed partial class UpdateExtensionMetadataRequest
    {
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
        /// 分类ID；null 清除分类；省略保留原分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::Qoder.Admin.MarketConnectorConfig? Config { get; set; }

        /// <summary>
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedRevision")]
        public long? ExpectedRevision { get; set; }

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
        /// Initializes a new instance of the <see cref="UpdateExtensionMetadataRequest" /> class.
        /// </summary>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="categoryId">
        /// 分类ID；null 清除分类；省略保留原分类。
        /// </param>
        /// <param name="config">
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </param>
        /// <param name="expectedRevision">
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateExtensionMetadataRequest(
            string? displayName,
            string? description,
            string? categoryId,
            global::Qoder.Admin.MarketConnectorConfig? config,
            long? expectedRevision,
            string? changeNote)
        {
            this.DisplayName = displayName;
            this.Description = description;
            this.CategoryId = categoryId;
            this.Config = config;
            this.ExpectedRevision = expectedRevision;
            this.ChangeNote = changeNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionMetadataRequest" /> class.
        /// </summary>
        public UpdateExtensionMetadataRequest()
        {
        }

    }
}