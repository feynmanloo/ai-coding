
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号用量事件分页结果。
    /// </summary>
    public sealed partial class ListServiceAccountUsageEventsResponse
    {
        /// <summary>
        /// 当前页事件列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageEvent>? Events { get; set; }

        /// <summary>
        /// 本次请求的每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 可选；下一页游标，为空时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountUsageEventsResponse" /> class.
        /// </summary>
        /// <param name="events">
        /// 当前页事件列表。
        /// </param>
        /// <param name="maxResults">
        /// 本次请求的每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 可选；下一页游标，为空时不返回。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListServiceAccountUsageEventsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageEvent>? events,
            int? maxResults,
            string? nextToken)
        {
            this.Events = events;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountUsageEventsResponse" /> class.
        /// </summary>
        public ListServiceAccountUsageEventsResponse()
        {
        }

    }
}