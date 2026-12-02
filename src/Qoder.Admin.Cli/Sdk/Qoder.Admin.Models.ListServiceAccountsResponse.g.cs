
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListServiceAccountsResponse
    {
        /// <summary>
        /// 服务账号列表；没有匹配账号时为空数组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceAccounts")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccount>? ServiceAccounts { get; set; }

        /// <summary>
        /// 每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标；没有下一页时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// 实际选中的账期；无可选账期时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selectedPeriod")]
        public global::Qoder.Admin.ServiceAccountPeriod? SelectedPeriod { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountsResponse" /> class.
        /// </summary>
        /// <param name="serviceAccounts">
        /// 服务账号列表；没有匹配账号时为空数组。
        /// </param>
        /// <param name="maxResults">
        /// 每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标；没有下一页时省略。
        /// </param>
        /// <param name="selectedPeriod">
        /// 实际选中的账期；无可选账期时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListServiceAccountsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccount>? serviceAccounts,
            int? maxResults,
            string? nextToken,
            global::Qoder.Admin.ServiceAccountPeriod? selectedPeriod)
        {
            this.ServiceAccounts = serviceAccounts;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
            this.SelectedPeriod = selectedPeriod;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountsResponse" /> class.
        /// </summary>
        public ListServiceAccountsResponse()
        {
        }

    }
}