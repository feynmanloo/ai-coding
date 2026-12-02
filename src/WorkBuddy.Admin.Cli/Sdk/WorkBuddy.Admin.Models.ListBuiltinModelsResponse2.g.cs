
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListBuiltinModelsResponse2
    {
        /// <summary>
        /// 内置模型列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.ListBuiltinModelsResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 内置模型列表
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBuiltinModelsResponse2(
            global::WorkBuddy.Admin.ListBuiltinModelsResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponse2" /> class.
        /// </summary>
        public ListBuiltinModelsResponse2()
        {
        }

    }
}