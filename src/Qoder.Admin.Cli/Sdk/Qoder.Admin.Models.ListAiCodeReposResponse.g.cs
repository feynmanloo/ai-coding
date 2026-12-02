
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 仓库列表（页码分页）。
    /// </summary>
    public sealed partial class ListAiCodeReposResponse
    {
        /// <summary>
        /// 仓库列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repos")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRepo>? Repos { get; set; }

        /// <summary>
        /// 总仓库数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// 当前页码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        public int? Page { get; set; }

        /// <summary>
        /// 每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perPage")]
        public int? PerPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeReposResponse" /> class.
        /// </summary>
        /// <param name="repos">
        /// 仓库列表。
        /// </param>
        /// <param name="totalCount">
        /// 总仓库数。
        /// </param>
        /// <param name="page">
        /// 当前页码。
        /// </param>
        /// <param name="perPage">
        /// 每页条数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAiCodeReposResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRepo>? repos,
            int? totalCount,
            int? page,
            int? perPage)
        {
            this.Repos = repos;
            this.TotalCount = totalCount;
            this.Page = page;
            this.PerPage = perPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeReposResponse" /> class.
        /// </summary>
        public ListAiCodeReposResponse()
        {
        }

    }
}