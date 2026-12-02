
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchCreateEmailInvitationsResponse
    {
        /// <summary>
        /// 创建成功的邮件邀请对象，同一批次共享 `batchId`。无成功项时为空数组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitations")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitation>? Invitations { get; set; }

        /// <summary>
        /// 失败项；无失败项时为空数组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failedEmails")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitationFailure>? FailedEmails { get; set; }

        /// <summary>
        /// 创建成功的邀请数。邮件异步发送，此值不表示送达数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalSent")]
        public int? TotalSent { get; set; }

        /// <summary>
        /// 失败项数量，包括校验失败和写入失败。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalFailed")]
        public int? TotalFailed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateEmailInvitationsResponse" /> class.
        /// </summary>
        /// <param name="invitations">
        /// 创建成功的邮件邀请对象，同一批次共享 `batchId`。无成功项时为空数组。
        /// </param>
        /// <param name="failedEmails">
        /// 失败项；无失败项时为空数组。
        /// </param>
        /// <param name="totalSent">
        /// 创建成功的邀请数。邮件异步发送，此值不表示送达数量。
        /// </param>
        /// <param name="totalFailed">
        /// 失败项数量，包括校验失败和写入失败。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateEmailInvitationsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitation>? invitations,
            global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitationFailure>? failedEmails,
            int? totalSent,
            int? totalFailed)
        {
            this.Invitations = invitations;
            this.FailedEmails = failedEmails;
            this.TotalSent = totalSent;
            this.TotalFailed = totalFailed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateEmailInvitationsResponse" /> class.
        /// </summary>
        public BatchCreateEmailInvitationsResponse()
        {
        }

    }
}