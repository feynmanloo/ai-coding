
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员用量事件分页结果。
    /// </summary>
    public sealed partial class ListMemberUsageEventsResponse
    {
        /// <summary>
        /// 用量记录列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usages")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.UsageEvent>? Usages { get; set; }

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
        /// Initializes a new instance of the <see cref="ListMemberUsageEventsResponse" /> class.
        /// </summary>
        /// <param name="usages">
        /// 用量记录列表。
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
        public ListMemberUsageEventsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.UsageEvent>? usages,
            int? maxResults,
            string? nextToken)
        {
            this.Usages = usages;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListMemberUsageEventsResponse" /> class.
        /// </summary>
        public ListMemberUsageEventsResponse()
        {
        }

    }
}