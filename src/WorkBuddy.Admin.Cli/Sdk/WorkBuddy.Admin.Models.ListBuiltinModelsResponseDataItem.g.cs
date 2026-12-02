
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListBuiltinModelsResponseDataItem
    {
        /// <summary>
        /// 内置模型唯一 ID<br/>
        /// Example: gpt-4o
        /// </summary>
        /// <example>gpt-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        /// 模型展示名称<br/>
        /// Example: GPT-4o
        /// </summary>
        /// <example>GPT-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 模型厂商（vendor）<br/>
        /// Example: openai
        /// </summary>
        /// <example>openai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// 是否启用<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// 可见范围（全员 / 指定白名单）<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListBuiltinModelsResponseDataItemScopeJsonConverter))]
        public global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope? Scope { get; set; }

        /// <summary>
        /// 可见用户 UUID 列表（Scope=specified 时非空）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 可见部门 ID 列表（Scope=specified 时非空）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponseDataItem" /> class.
        /// </summary>
        /// <param name="modelId">
        /// 内置模型唯一 ID<br/>
        /// Example: gpt-4o
        /// </param>
        /// <param name="displayName">
        /// 模型展示名称<br/>
        /// Example: GPT-4o
        /// </param>
        /// <param name="provider">
        /// 模型厂商（vendor）<br/>
        /// Example: openai
        /// </param>
        /// <param name="enabled">
        /// 是否启用<br/>
        /// Example: true
        /// </param>
        /// <param name="scope">
        /// 可见范围（全员 / 指定白名单）<br/>
        /// Example: all
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时非空）
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时非空）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBuiltinModelsResponseDataItem(
            string? modelId,
            string? displayName,
            string? provider,
            bool? enabled,
            global::WorkBuddy.Admin.ListBuiltinModelsResponseDataItemScope? scope,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.ModelId = modelId;
            this.DisplayName = displayName;
            this.Provider = provider;
            this.Enabled = enabled;
            this.Scope = scope;
            this.UserIds = userIds;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuiltinModelsResponseDataItem" /> class.
        /// </summary>
        public ListBuiltinModelsResponseDataItem()
        {
        }

    }
}