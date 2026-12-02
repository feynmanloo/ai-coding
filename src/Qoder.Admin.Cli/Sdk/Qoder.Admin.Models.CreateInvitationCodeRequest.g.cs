
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateInvitationCodeRequest
    {
        /// <summary>
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operatorUserId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OperatorUserId { get; set; }

        /// <summary>
        /// 未来的 RFC 3339 时间戳。省略或传 `null` 表示永不过期。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInvitationCodeRequest" /> class.
        /// </summary>
        /// <param name="operatorUserId">
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </param>
        /// <param name="expiresAt">
        /// 未来的 RFC 3339 时间戳。省略或传 `null` 表示永不过期。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateInvitationCodeRequest(
            string operatorUserId,
            global::System.DateTime? expiresAt)
        {
            this.OperatorUserId = operatorUserId ?? throw new global::System.ArgumentNullException(nameof(operatorUserId));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInvitationCodeRequest" /> class.
        /// </summary>
        public CreateInvitationCodeRequest()
        {
        }

    }
}