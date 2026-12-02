
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListOpenApiLogsData
    {
        /// <summary>
        /// 日志列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.OpenApiLog>? Items { get; set; }

        /// <summary>
        /// 分页信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public global::Trae.Admin.TraePagination? Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiLogsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 日志列表。
        /// </param>
        /// <param name="pagination">
        /// 分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOpenApiLogsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.OpenApiLog>? items,
            global::Trae.Admin.TraePagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiLogsData" /> class.
        /// </summary>
        public ListOpenApiLogsData()
        {
        }

    }
}