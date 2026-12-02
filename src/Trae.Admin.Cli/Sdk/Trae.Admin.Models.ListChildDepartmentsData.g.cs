
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListChildDepartmentsData
    {
        /// <summary>
        /// 子部门列表。递归查询时，`parent_department_id` 为真实父部门 ID，可能不等于请求路径中的 `id`。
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
        /// Initializes a new instance of the <see cref="ListChildDepartmentsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 子部门列表。递归查询时，`parent_department_id` 为真实父部门 ID，可能不等于请求路径中的 `id`。
        /// </param>
        /// <param name="pagination">
        /// 分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListChildDepartmentsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.Department>? items,
            global::Trae.Admin.TraePagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListChildDepartmentsData" /> class.
        /// </summary>
        public ListChildDepartmentsData()
        {
        }

    }
}