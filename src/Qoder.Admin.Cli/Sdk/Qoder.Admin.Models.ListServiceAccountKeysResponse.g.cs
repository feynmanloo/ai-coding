
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListServiceAccountKeysResponse
    {
        /// <summary>
        /// Key 列表（不含明文 token）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keys")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountKey>? Keys { get; set; }

        /// <summary>
        /// 每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标；不存在表示无更多数据（最后一页可以包含数据）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountKeysResponse" /> class.
        /// </summary>
        /// <param name="keys">
        /// Key 列表（不含明文 token）。
        /// </param>
        /// <param name="maxResults">
        /// 每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标；不存在表示无更多数据（最后一页可以包含数据）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListServiceAccountKeysResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountKey>? keys,
            int? maxResults,
            string? nextToken)
        {
            this.Keys = keys;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountKeysResponse" /> class.
        /// </summary>
        public ListServiceAccountKeysResponse()
        {
        }

    }
}