
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 统一模型列表
    /// </summary>
    public sealed partial class ListModelsResponseData
    {
        /// <summary>
        /// 模型项数组
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListModelsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// 过滤后的模型总数<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public long? TotalCount { get; set; }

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
        /// Initializes a new instance of the <see cref="ListModelsResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 模型项数组
        /// </param>
        /// <param name="totalCount">
        /// 过滤后的模型总数<br/>
        /// Example: 12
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
        public ListModelsResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListModelsResponseDataItem>? items,
            long? totalCount,
            int? pageNum,
            int? pageSize)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListModelsResponseData" /> class.
        /// </summary>
        public ListModelsResponseData()
        {
        }

    }
}