
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单个邮箱的邀请失败项。
    /// </summary>
    public sealed partial class EmailInvitationFailure
    {
        /// <summary>
        /// 失败的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 失败原因，可能是错误码或文本，请保留原值以便排查。已知取值：<br/>
        /// `invalid email format`（邮箱格式无效）、`duplicate email in batch`（规范化后同批次重复）、<br/>
        /// `pending invitation already exists for this email`（已有待接受的邀请）、<br/>
        /// `this email has already joined the organization`（已有已接受的邀请记录）、<br/>
        /// `OrgEmailInvitationUserInAnotherOrg`（用户已有组织成员关系，也可能已在当前组织中）、<br/>
        /// `OrgEmailInvitationDomainOwnedByAnotherOrg`（邮箱域名由其他组织管理）、<br/>
        /// `OrgEmailInvitationDomainNotMatched`（启用域名校验时邮箱不匹配本组织已验证域名）、<br/>
        /// `internal_error_batch_write_failed`（批量写入失败，仅针对失败项排查或重试）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailInvitationFailure" /> class.
        /// </summary>
        /// <param name="email">
        /// 失败的邮箱。
        /// </param>
        /// <param name="reason">
        /// 失败原因，可能是错误码或文本，请保留原值以便排查。已知取值：<br/>
        /// `invalid email format`（邮箱格式无效）、`duplicate email in batch`（规范化后同批次重复）、<br/>
        /// `pending invitation already exists for this email`（已有待接受的邀请）、<br/>
        /// `this email has already joined the organization`（已有已接受的邀请记录）、<br/>
        /// `OrgEmailInvitationUserInAnotherOrg`（用户已有组织成员关系，也可能已在当前组织中）、<br/>
        /// `OrgEmailInvitationDomainOwnedByAnotherOrg`（邮箱域名由其他组织管理）、<br/>
        /// `OrgEmailInvitationDomainNotMatched`（启用域名校验时邮箱不匹配本组织已验证域名）、<br/>
        /// `internal_error_batch_write_failed`（批量写入失败，仅针对失败项排查或重试）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmailInvitationFailure(
            string? email,
            string? reason)
        {
            this.Email = email;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailInvitationFailure" /> class.
        /// </summary>
        public EmailInvitationFailure()
        {
        }

    }
}