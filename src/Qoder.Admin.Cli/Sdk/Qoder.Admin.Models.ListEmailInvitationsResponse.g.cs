
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEmailInvitationsResponse
    {
        /// <summary>
        /// 邀请数组；空列表为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitations")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitation>? Invitations { get; set; }

        /// <summary>
        /// 本次采用的每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标，有下一页时返回；最后一页省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEmailInvitationsResponse" /> class.
        /// </summary>
        /// <param name="invitations">
        /// 邀请数组；空列表为 `[]`。
        /// </param>
        /// <param name="maxResults">
        /// 本次采用的每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标，有下一页时返回；最后一页省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEmailInvitationsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.EmailInvitation>? invitations,
            int? maxResults,
            string? nextToken)
        {
            this.Invitations = invitations;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEmailInvitationsResponse" /> class.
        /// </summary>
        public ListEmailInvitationsResponse()
        {
        }

    }
}