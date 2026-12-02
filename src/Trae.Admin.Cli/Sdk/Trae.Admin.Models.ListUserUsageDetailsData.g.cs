
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListUserUsageDetailsData
    {
        /// <summary>
        /// 用量明细列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailItem>? Items { get; set; }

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
        /// Initializes a new instance of the <see cref="ListUserUsageDetailsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 用量明细列表。
        /// </param>
        /// <param name="pagination">
        /// 分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListUserUsageDetailsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailItem>? items,
            global::Trae.Admin.TraePagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListUserUsageDetailsData" /> class.
        /// </summary>
        public ListUserUsageDetailsData()
        {
        }

    }
}