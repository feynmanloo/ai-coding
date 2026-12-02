
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 自定义模型列表
    /// </summary>
    public sealed partial class ListCustomModelsResponseData
    {
        /// <summary>
        /// 自定义模型项数组
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListCustomModelsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCustomModelsResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 自定义模型项数组
        /// </param>
        /// <param name="totalCount">
        /// Example: 5
        /// </param>
        /// <param name="pageNum">
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Example: 20
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCustomModelsResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListCustomModelsResponseDataItem>? items,
            int? totalCount,
            int? pageNum,
            int? pageSize)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCustomModelsResponseData" /> class.
        /// </summary>
        public ListCustomModelsResponseData()
        {
        }

    }
}