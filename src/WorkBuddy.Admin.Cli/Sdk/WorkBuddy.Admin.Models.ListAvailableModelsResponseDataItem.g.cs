
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListAvailableModelsResponseDataItem
    {
        /// <summary>
        /// 模型 ID（内置模型为 catalog id，自定义模型为 DB 主键字符串化）<br/>
        /// Example: gpt-4o
        /// </summary>
        /// <example>gpt-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        /// 展示名称<br/>
        /// Example: GPT-4o
        /// </summary>
        /// <example>GPT-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 模型类型<br/>
        /// Example: builtin
        /// </summary>
        /// <example>builtin</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListAvailableModelsResponseDataItemModelTypeJsonConverter))]
        public global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType? ModelType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAvailableModelsResponseDataItem" /> class.
        /// </summary>
        /// <param name="modelId">
        /// 模型 ID（内置模型为 catalog id，自定义模型为 DB 主键字符串化）<br/>
        /// Example: gpt-4o
        /// </param>
        /// <param name="displayName">
        /// 展示名称<br/>
        /// Example: GPT-4o
        /// </param>
        /// <param name="modelType">
        /// 模型类型<br/>
        /// Example: builtin
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAvailableModelsResponseDataItem(
            string? modelId,
            string? displayName,
            global::WorkBuddy.Admin.ListAvailableModelsResponseDataItemModelType? modelType)
        {
            this.ModelId = modelId;
            this.DisplayName = displayName;
            this.ModelType = modelType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAvailableModelsResponseDataItem" /> class.
        /// </summary>
        public ListAvailableModelsResponseDataItem()
        {
        }

    }
}