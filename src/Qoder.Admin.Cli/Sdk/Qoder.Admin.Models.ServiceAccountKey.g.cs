
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 长期 Service Account Key（不含明文 token）。`status=active` 仅表示未被吊销；若 `isExpired=true`，该 Key 同样不能用于认证。
    /// </summary>
    public sealed partial class ServiceAccountKey
    {
        /// <summary>
        /// Key ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 所属组织 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 所属服务账号 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceAccountId")]
        public string? ServiceAccountId { get; set; }

        /// <summary>
        /// Key 名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 脱敏后的 Token 展示值，不可用于认证。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenDisplay")]
        public string? TokenDisplay { get; set; }

        /// <summary>
        /// Key 允许的权限范围，多个 Scope 使用空格分隔。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        /// `active` 或 `revoked`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ServiceAccountKeyStatusJsonConverter))]
        public global::Qoder.Admin.ServiceAccountKeyStatus? Status { get; set; }

        /// <summary>
        /// 过期时间；未设置时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 最近一次成功使用时间；从未使用时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastUsedAt")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// 创建操作主体 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间，UTC RFC 3339。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间，UTC RFC 3339。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 当前时间是否已超过 `expiresAt`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isExpired")]
        public bool? IsExpired { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountKey" /> class.
        /// </summary>
        /// <param name="id">
        /// Key ID。
        /// </param>
        /// <param name="organizationId">
        /// 所属组织 ID。
        /// </param>
        /// <param name="serviceAccountId">
        /// 所属服务账号 ID。
        /// </param>
        /// <param name="name">
        /// Key 名称。
        /// </param>
        /// <param name="tokenDisplay">
        /// 脱敏后的 Token 展示值，不可用于认证。
        /// </param>
        /// <param name="scope">
        /// Key 允许的权限范围，多个 Scope 使用空格分隔。
        /// </param>
        /// <param name="status">
        /// `active` 或 `revoked`。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间；未设置时不返回。
        /// </param>
        /// <param name="lastUsedAt">
        /// 最近一次成功使用时间；从未使用时不返回。
        /// </param>
        /// <param name="createdBy">
        /// 创建操作主体 ID。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，UTC RFC 3339。
        /// </param>
        /// <param name="updatedAt">
        /// 更新时间，UTC RFC 3339。
        /// </param>
        /// <param name="isExpired">
        /// 当前时间是否已超过 `expiresAt`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountKey(
            string? id,
            string? organizationId,
            string? serviceAccountId,
            string? name,
            string? tokenDisplay,
            string? scope,
            global::Qoder.Admin.ServiceAccountKeyStatus? status,
            global::System.DateTime? expiresAt,
            global::System.DateTime? lastUsedAt,
            string? createdBy,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            bool? isExpired)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.ServiceAccountId = serviceAccountId;
            this.Name = name;
            this.TokenDisplay = tokenDisplay;
            this.Scope = scope;
            this.Status = status;
            this.ExpiresAt = expiresAt;
            this.LastUsedAt = lastUsedAt;
            this.CreatedBy = createdBy;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.IsExpired = isExpired;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountKey" /> class.
        /// </summary>
        public ServiceAccountKey()
        {
        }

    }
}