
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResendEmailInvitationResponse
    {
        /// <summary>
        /// 邮件邀请对象。时间字段为 RFC 3339 字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitation")]
        public global::Qoder.Admin.EmailInvitation? Invitation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResendEmailInvitationResponse" /> class.
        /// </summary>
        /// <param name="invitation">
        /// 邮件邀请对象。时间字段为 RFC 3339 字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResendEmailInvitationResponse(
            global::Qoder.Admin.EmailInvitation? invitation)
        {
            this.Invitation = invitation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResendEmailInvitationResponse" /> class.
        /// </summary>
        public ResendEmailInvitationResponse()
        {
        }

    }
}