
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateInvitationCodeResponse
    {
        /// <summary>
        /// 邀请码对象。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitationCode")]
        public global::Qoder.Admin.InvitationCode? InvitationCode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInvitationCodeResponse" /> class.
        /// </summary>
        /// <param name="invitationCode">
        /// 邀请码对象。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateInvitationCodeResponse(
            global::Qoder.Admin.InvitationCode? invitationCode)
        {
            this.InvitationCode = invitationCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInvitationCodeResponse" /> class.
        /// </summary>
        public CreateInvitationCodeResponse()
        {
        }

    }
}