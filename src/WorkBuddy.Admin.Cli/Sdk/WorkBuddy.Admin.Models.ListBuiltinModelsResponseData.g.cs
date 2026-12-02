
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 内置模型列表
    /// </summary>
    public sealed partial class ListBuiltinModelsResponseData
    {
        /// <summary>
        /// 内置模型项数组
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 内置模型项数组
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBuiltinModelsResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponseData" /> class.
        /// </summary>
        public ListBuiltinModelsResponseData()
        {
        }

    }
}