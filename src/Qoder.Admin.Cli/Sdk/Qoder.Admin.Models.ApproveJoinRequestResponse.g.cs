
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApproveJoinRequestResponse
    {
        /// <summary>
        /// 加入组织的申请（接口中字段名为 `invitation(s)`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitation")]
        public global::Qoder.Admin.JoinRequest? Invitation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApproveJoinRequestResponse" /> class.
        /// </summary>
        /// <param name="invitation">
        /// 加入组织的申请（接口中字段名为 `invitation(s)`）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApproveJoinRequestResponse(
            global::Qoder.Admin.JoinRequest? invitation)
        {
            this.Invitation = invitation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApproveJoinRequestResponse" /> class.
        /// </summary>
        public ApproveJoinRequestResponse()
        {
        }

    }
}