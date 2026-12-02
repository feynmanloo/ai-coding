
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 分页信息。
    /// </summary>
    public sealed partial class TraePagination
    {
        /// <summary>
        /// 当前页码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        public int? Page { get; set; }

        /// <summary>
        /// 每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 总记录数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 总页数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_pages")]
        public int? TotalPages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TraePagination" /> class.
        /// </summary>
        /// <param name="page">
        /// 当前页码。
        /// </param>
        /// <param name="pageSize">
        /// 每页条数。
        /// </param>
        /// <param name="total">
        /// 总记录数。
        /// </param>
        /// <param name="totalPages">
        /// 总页数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TraePagination(
            int? page,
            int? pageSize,
            long? total,
            int? totalPages)
        {
            this.Page = page;
            this.PageSize = pageSize;
            this.Total = total;
            this.TotalPages = totalPages;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraePagination" /> class.
        /// </summary>
        public TraePagination()
        {
        }

    }
}