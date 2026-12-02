
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListAvailableModelsResponseData
    {
        /// <summary>
        /// 回显的查询用户 UUID<br/>
        /// Example: a1b2c3d4-e5f6-7890-abcd-ef1234567890
        /// </summary>
        /// <example>a1b2c3d4-e5f6-7890-abcd-ef1234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 可用模型总数（等价于 items 的长度）<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// 该用户最终可用的模型列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListAvailableModelsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAvailableModelsResponseData" /> class.
        /// </summary>
        /// <param name="userId">
        /// 回显的查询用户 UUID<br/>
        /// Example: a1b2c3d4-e5f6-7890-abcd-ef1234567890
        /// </param>
        /// <param name="totalCount">
        /// 可用模型总数（等价于 items 的长度）<br/>
        /// Example: 3
        /// </param>
        /// <param name="items">
        /// 该用户最终可用的模型列表
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAvailableModelsResponseData(
            string? userId,
            int? totalCount,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListAvailableModelsResponseDataItem>? items)
        {
            this.UserId = userId;
            this.TotalCount = totalCount;
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAvailableModelsResponseData" /> class.
        /// </summary>
        public ListAvailableModelsResponseData()
        {
        }

    }
}