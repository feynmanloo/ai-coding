
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListBillingGroupsResponse
    {
        /// <summary>
        /// 计费组列表；第一页首行可能为系统生成的 `Unassigned` 行（不计入 `maxResults`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingGroups")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroup>? BillingGroups { get; set; }

        /// <summary>
        /// 本页请求的每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标（不透明值）；最后一页省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// `currentUsed` 和 `isBlocked` 所对应的统计期间；无可用期间时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selectedPeriod")]
        public global::Qoder.Admin.BillingGroupPeriod? SelectedPeriod { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingGroupsResponse" /> class.
        /// </summary>
        /// <param name="billingGroups">
        /// 计费组列表；第一页首行可能为系统生成的 `Unassigned` 行（不计入 `maxResults`）。
        /// </param>
        /// <param name="maxResults">
        /// 本页请求的每页条数。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标（不透明值）；最后一页省略。
        /// </param>
        /// <param name="selectedPeriod">
        /// `currentUsed` 和 `isBlocked` 所对应的统计期间；无可用期间时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBillingGroupsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroup>? billingGroups,
            int? maxResults,
            string? nextToken,
            global::Qoder.Admin.BillingGroupPeriod? selectedPeriod)
        {
            this.BillingGroups = billingGroups;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
            this.SelectedPeriod = selectedPeriod;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingGroupsResponse" /> class.
        /// </summary>
        public ListBillingGroupsResponse()
        {
        }

    }
}