
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListMembersResponse
    {
        /// <summary>
        /// 成员列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.Member>? Members { get; set; }

        /// <summary>
        /// 本次请求的每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标，最后一页不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListMembersResponse" /> class.
        /// </summary>
        /// <param name="members">
        /// 成员列表。
        /// </param>
        /// <param name="maxResults">
        /// 本次请求的每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标，最后一页不返回。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListMembersResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.Member>? members,
            int? maxResults,
            string? nextToken)
        {
            this.Members = members;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListMembersResponse" /> class.
        /// </summary>
        public ListMembersResponse()
        {
        }

    }
}