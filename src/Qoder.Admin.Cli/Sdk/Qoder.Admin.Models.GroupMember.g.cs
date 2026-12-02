
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 群组成员。不会返回成员角色或计费组，如需这些字段请使用成员 API。
    /// </summary>
    public sealed partial class GroupMember
    {
        /// <summary>
        /// 组织成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// 用户 ID；添加或移除群组成员时使用该值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// 成员名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 成员邮箱；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 组织成员状态，例如 `ENABLED` 或 `DISABLED`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Status { get; set; }

        /// <summary>
        /// 用户加入组织的时间；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinedAt")]
        public global::System.DateTime? JoinedAt { get; set; }

        /// <summary>
        /// 当前个人用量上限；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usageLimit")]
        public global::Qoder.Admin.GroupMemberUsageLimit? UsageLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupMember" /> class.
        /// </summary>
        /// <param name="id">
        /// 组织成员 ID。
        /// </param>
        /// <param name="userId">
        /// 用户 ID；添加或移除群组成员时使用该值。
        /// </param>
        /// <param name="name">
        /// 成员名称。
        /// </param>
        /// <param name="status">
        /// 组织成员状态，例如 `ENABLED` 或 `DISABLED`。
        /// </param>
        /// <param name="email">
        /// 成员邮箱；不可用时省略。
        /// </param>
        /// <param name="joinedAt">
        /// 用户加入组织的时间；不可用时省略。
        /// </param>
        /// <param name="usageLimit">
        /// 当前个人用量上限；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GroupMember(
            string id,
            string userId,
            string name,
            string status,
            string? email,
            global::System.DateTime? joinedAt,
            global::Qoder.Admin.GroupMemberUsageLimit? usageLimit)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Email = email;
            this.Status = status ?? throw new global::System.ArgumentNullException(nameof(status));
            this.JoinedAt = joinedAt;
            this.UsageLimit = usageLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupMember" /> class.
        /// </summary>
        public GroupMember()
        {
        }

    }
}