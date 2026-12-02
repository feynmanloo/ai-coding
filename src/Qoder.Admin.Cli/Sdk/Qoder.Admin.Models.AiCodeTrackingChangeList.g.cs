
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AiCodeTrackingChangeList
    {
        /// <summary>
        /// Change 明细列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChange>? Items { get; set; }

        /// <summary>
        /// 偏移量分页信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public global::Qoder.Admin.AiCodeTrackingPagination? Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChangeList" /> class.
        /// </summary>
        /// <param name="items">
        /// Change 明细列表。
        /// </param>
        /// <param name="pagination">
        /// 偏移量分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeTrackingChangeList(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChange>? items,
            global::Qoder.Admin.AiCodeTrackingPagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChangeList" /> class.
        /// </summary>
        public AiCodeTrackingChangeList()
        {
        }

    }
}