
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 邮件邀请对象。时间字段为 RFC 3339 字符串。
    /// </summary>
    public sealed partial class EmailInvitation
    {
        /// <summary>
        /// 邀请 UUID，用于后续撤销、重发或删除。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 组织 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 受邀邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 邮件邀请预分配角色。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.EmailInvitationRoleJsonConverter))]
        public global::Qoder.Admin.EmailInvitationRole? Role { get; set; }

        /// <summary>
        /// 邮件邀请状态：`PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.EmailInvitationStatusJsonConverter))]
        public global::Qoder.Admin.EmailInvitationStatus? Status { get; set; }

        /// <summary>
        /// 过期时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 加入后的用户 ID，无值时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinedUserId")]
        public string? JoinedUserId { get; set; }

        /// <summary>
        /// 加入时间，无值时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinedAt")]
        public global::System.DateTime? JoinedAt { get; set; }

        /// <summary>
        /// 已记录的邮件发送时间，无值时省略。当前发送流程不保证更新此字段，不能用它判断邮件是否送达。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emailSentAt")]
        public global::System.DateTime? EmailSentAt { get; set; }

        /// <summary>
        /// 撤销时间，无值时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancelledAt")]
        public global::System.DateTime? CancelledAt { get; set; }

        /// <summary>
        /// 批次 ID，无值时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("batchId")]
        public string? BatchId { get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailInvitation" /> class.
        /// </summary>
        /// <param name="id">
        /// 邀请 UUID，用于后续撤销、重发或删除。
        /// </param>
        /// <param name="organizationId">
        /// 组织 ID。
        /// </param>
        /// <param name="email">
        /// 受邀邮箱。
        /// </param>
        /// <param name="role">
        /// 邮件邀请预分配角色。
        /// </param>
        /// <param name="status">
        /// 邮件邀请状态：`PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间。
        /// </param>
        /// <param name="joinedUserId">
        /// 加入后的用户 ID，无值时省略。
        /// </param>
        /// <param name="joinedAt">
        /// 加入时间，无值时省略。
        /// </param>
        /// <param name="emailSentAt">
        /// 已记录的邮件发送时间，无值时省略。当前发送流程不保证更新此字段，不能用它判断邮件是否送达。
        /// </param>
        /// <param name="cancelledAt">
        /// 撤销时间，无值时省略。
        /// </param>
        /// <param name="batchId">
        /// 批次 ID，无值时省略。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间。
        /// </param>
        /// <param name="updatedAt">
        /// 更新时间。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmailInvitation(
            string? id,
            string? organizationId,
            string? email,
            global::Qoder.Admin.EmailInvitationRole? role,
            global::Qoder.Admin.EmailInvitationStatus? status,
            global::System.DateTime? expiresAt,
            string? joinedUserId,
            global::System.DateTime? joinedAt,
            global::System.DateTime? emailSentAt,
            global::System.DateTime? cancelledAt,
            string? batchId,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.Email = email;
            this.Role = role;
            this.Status = status;
            this.ExpiresAt = expiresAt;
            this.JoinedUserId = joinedUserId;
            this.JoinedAt = joinedAt;
            this.EmailSentAt = emailSentAt;
            this.CancelledAt = cancelledAt;
            this.BatchId = batchId;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailInvitation" /> class.
        /// </summary>
        public EmailInvitation()
        {
        }

    }
}