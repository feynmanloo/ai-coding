
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 群组成员分页列表。
    /// </summary>
    public sealed partial class ListGroupMembersResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.GroupMember>? Members { get; set; }

        /// <summary>
        /// 本页请求的每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标；最后一页省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupMembersResponse" /> class.
        /// </summary>
        /// <param name="members"></param>
        /// <param name="maxResults">
        /// 本页请求的每页条数。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标；最后一页省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListGroupMembersResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.GroupMember>? members,
            int? maxResults,
            string? nextToken)
        {
            this.Members = members;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupMembersResponse" /> class.
        /// </summary>
        public ListGroupMembersResponse()
        {
        }

    }
}