
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 组织成员。
    /// </summary>
    public sealed partial class Member
    {
        /// <summary>
        /// 成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 用户 ID（UUID）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 成员邮箱；部分成员记录可能不返回该字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 角色名称（如 `org_admin`、`org_member`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// 成员状态：`ENABLED`（正常）、`DISABLED`（已停用）、`UNACTIVATED`（未激活）、`APPROVE_PENDING`（待审批）、`APPROVE_DECLINED`（审批拒绝）、`DELETED`（已移除）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MemberStatusJsonConverter))]
        public global::Qoder.Admin.MemberStatus? Status { get; set; }

        /// <summary>
        /// 加入时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinedAt")]
        public global::System.DateTime? JoinedAt { get; set; }

        /// <summary>
        /// 删除时间（ISO 8601），仅在成员已被删除时返回，未删除时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deletedAt")]
        public global::System.DateTime? DeletedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Member" /> class.
        /// </summary>
        /// <param name="id">
        /// 成员 ID。
        /// </param>
        /// <param name="userId">
        /// 用户 ID（UUID）。
        /// </param>
        /// <param name="name">
        /// 成员名称。
        /// </param>
        /// <param name="email">
        /// 成员邮箱；部分成员记录可能不返回该字段。
        /// </param>
        /// <param name="role">
        /// 角色名称（如 `org_admin`、`org_member`）。
        /// </param>
        /// <param name="status">
        /// 成员状态：`ENABLED`（正常）、`DISABLED`（已停用）、`UNACTIVATED`（未激活）、`APPROVE_PENDING`（待审批）、`APPROVE_DECLINED`（审批拒绝）、`DELETED`（已移除）。
        /// </param>
        /// <param name="joinedAt">
        /// 加入时间（ISO 8601）。
        /// </param>
        /// <param name="deletedAt">
        /// 删除时间（ISO 8601），仅在成员已被删除时返回，未删除时不返回。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Member(
            string? id,
            string? userId,
            string? name,
            string? email,
            string? role,
            global::Qoder.Admin.MemberStatus? status,
            global::System.DateTime? joinedAt,
            global::System.DateTime? deletedAt)
        {
            this.Id = id;
            this.UserId = userId;
            this.Name = name;
            this.Email = email;
            this.Role = role;
            this.Status = status;
            this.JoinedAt = joinedAt;
            this.DeletedAt = deletedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Member" /> class.
        /// </summary>
        public Member()
        {
        }

    }
}