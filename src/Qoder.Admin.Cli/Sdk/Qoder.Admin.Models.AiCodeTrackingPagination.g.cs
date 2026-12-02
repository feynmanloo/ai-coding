
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 偏移量分页信息。
    /// </summary>
    public sealed partial class AiCodeTrackingPagination
    {
        /// <summary>
        /// 当前页码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentPage")]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// 每页条数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 总记录数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalItems")]
        public long? TotalItems { get; set; }

        /// <summary>
        /// 总页数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalPages")]
        public int? TotalPages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingPagination" /> class.
        /// </summary>
        /// <param name="currentPage">
        /// 当前页码。
        /// </param>
        /// <param name="pageSize">
        /// 每页条数。
        /// </param>
        /// <param name="totalItems">
        /// 总记录数。
        /// </param>
        /// <param name="totalPages">
        /// 总页数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeTrackingPagination(
            int? currentPage,
            int? pageSize,
            long? totalItems,
            int? totalPages)
        {
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
            this.TotalItems = totalItems;
            this.TotalPages = totalPages;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingPagination" /> class.
        /// </summary>
        public AiCodeTrackingPagination()
        {
        }

    }
}