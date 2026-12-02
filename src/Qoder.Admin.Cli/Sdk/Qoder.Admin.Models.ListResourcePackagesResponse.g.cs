
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 组织共享资源包分页结果。
    /// </summary>
    public sealed partial class ListResourcePackagesResponse
    {
        /// <summary>
        /// 当前页资源包列表；无记录时为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourcePackages")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.UsageResourcePackage>? ResourcePackages { get; set; }

        /// <summary>
        /// 本次请求实际采用的每页数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxResults")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// 下一页游标，可省略；不存在或为空表示结束。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListResourcePackagesResponse" /> class.
        /// </summary>
        /// <param name="resourcePackages">
        /// 当前页资源包列表；无记录时为 `[]`。
        /// </param>
        /// <param name="maxResults">
        /// 本次请求实际采用的每页数量。
        /// </param>
        /// <param name="nextToken">
        /// 下一页游标，可省略；不存在或为空表示结束。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListResourcePackagesResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.UsageResourcePackage>? resourcePackages,
            int? maxResults,
            string? nextToken)
        {
            this.ResourcePackages = resourcePackages;
            this.MaxResults = maxResults;
            this.NextToken = nextToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListResourcePackagesResponse" /> class.
        /// </summary>
        public ListResourcePackagesResponse()
        {
        }

    }
}