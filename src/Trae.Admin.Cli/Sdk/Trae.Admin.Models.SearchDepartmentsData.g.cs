
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchDepartmentsData
    {
        /// <summary>
        /// 匹配的部门列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.Department>? Items { get; set; }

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
        /// Initializes a new instance of the <see cref="SearchDepartmentsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 匹配的部门列表。
        /// </param>
        /// <param name="pagination">
        /// 分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchDepartmentsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.Department>? items,
            global::Trae.Admin.TraePagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchDepartmentsData" /> class.
        /// </summary>
        public SearchDepartmentsData()
        {
        }

    }
}