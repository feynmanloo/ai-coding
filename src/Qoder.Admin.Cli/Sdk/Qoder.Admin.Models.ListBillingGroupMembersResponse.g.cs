
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListBillingGroupMembersResponse
    {
        /// <summary>
        /// 成员列表；无当前成员（包括未知计费组 ID）时为空数组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupMember>? Members { get; set; }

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
        /// Initializes a new instance of the <see cref="ListBillingGroupMembersResponse" /> class.
        /// </summary>
        /// <param name="members">
        /// 成员列表；无当前成员（包括未知计费组 ID）时为空数组。
        /// </param>
        /// <param name="maxResults">
        /// 本页请求的每页条数。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标；最后一页省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBillingGroupMembersResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupMember>? members,
            int? maxResults,
            string? nextToken)
        {
            this.Members = members;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingGroupMembersResponse" /> class.
        /// </summary>
        public ListBillingGroupMembersResponse()
        {
        }

    }
}