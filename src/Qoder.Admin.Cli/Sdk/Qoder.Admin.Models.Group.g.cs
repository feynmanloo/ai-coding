
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 组织群组（用户组）。`source` 为 `manual` 时可写；其他来源只读并返回 `isManaged` 为 true。
    /// </summary>
    public sealed partial class Group
    {
        /// <summary>
        /// 群组 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// 组织 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        /// 群组名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// 描述；为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 群组来源，例如 `manual` 或 `scim`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Source { get; set; }

        /// <summary>
        /// 来源系统中的群组 ID；为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalId")]
        public string? ExternalId { get; set; }

        /// <summary>
        /// 同步类型，例如 `scim`；为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("syncType")]
        public string? SyncType { get; set; }

        /// <summary>
        /// 成员关系是否由外部来源托管。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isManaged")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsManaged { get; set; }

        /// <summary>
        /// 创建人用户 ID；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creatorId")]
        public string? CreatorId { get; set; }

        /// <summary>
        /// 创建时间，ISO 8601 格式；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 最后更新时间，ISO 8601 格式；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 当前群组成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MemberCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Group" /> class.
        /// </summary>
        /// <param name="id">
        /// 群组 ID。
        /// </param>
        /// <param name="organizationId">
        /// 组织 ID。
        /// </param>
        /// <param name="displayName">
        /// 群组名称。
        /// </param>
        /// <param name="source">
        /// 群组来源，例如 `manual` 或 `scim`。
        /// </param>
        /// <param name="isManaged">
        /// 成员关系是否由外部来源托管。
        /// </param>
        /// <param name="memberCount">
        /// 当前群组成员数。
        /// </param>
        /// <param name="description">
        /// 描述；为空时省略。
        /// </param>
        /// <param name="externalId">
        /// 来源系统中的群组 ID；为空时省略。
        /// </param>
        /// <param name="syncType">
        /// 同步类型，例如 `scim`；为空时省略。
        /// </param>
        /// <param name="creatorId">
        /// 创建人用户 ID；不可用时省略。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，ISO 8601 格式；不可用时省略。
        /// </param>
        /// <param name="updatedAt">
        /// 最后更新时间，ISO 8601 格式；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Group(
            string id,
            string organizationId,
            string displayName,
            string source,
            bool isManaged,
            int memberCount,
            string? description,
            string? externalId,
            string? syncType,
            string? creatorId,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Description = description;
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
            this.ExternalId = externalId;
            this.SyncType = syncType;
            this.IsManaged = isManaged;
            this.CreatorId = creatorId;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.MemberCount = memberCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Group" /> class.
        /// </summary>
        public Group()
        {
        }

    }
}