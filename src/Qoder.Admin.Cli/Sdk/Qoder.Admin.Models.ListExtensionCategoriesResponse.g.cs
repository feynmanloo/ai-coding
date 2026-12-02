
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListExtensionCategoriesResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categories")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCategory>? Categories { get; set; }

        /// <summary>
        /// 本页请求的每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标；最后一页为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExtensionCategoriesResponse" /> class.
        /// </summary>
        /// <param name="categories"></param>
        /// <param name="maxResults">
        /// 本页请求的每页条数。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标；最后一页为空字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListExtensionCategoriesResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.MarketExtensionCategory>? categories,
            int? maxResults,
            string? nextToken)
        {
            this.Categories = categories;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExtensionCategoriesResponse" /> class.
        /// </summary>
        public ListExtensionCategoriesResponse()
        {
        }

    }
}