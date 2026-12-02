
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListModelsResponseDataItem
    {
        /// <summary>
        /// 复合模型标识（builtin:&lt;id&gt; / custom:&lt;id&gt;）<br/>
        /// Example: custom:123
        /// </summary>
        /// <example>custom:123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        /// 模型来源<br/>
        /// Example: custom
        /// </summary>
        /// <example>custom</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemSourceJsonConverter))]
        public global::WorkBuddy.Admin.ListModelsResponseDataItemSource? Source { get; set; }

        /// <summary>
        /// 模型展示名称<br/>
        /// Example: My GPT-4
        /// </summary>
        /// <example>My GPT-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 模型供应商<br/>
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
        /// 作用范围（全员 / 指定白名单）<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListModelsResponseDataItemScopeJsonConverter))]
        public global::WorkBuddy.Admin.ListModelsResponseDataItemScope? Scope { get; set; }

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
        /// Initializes a new instance of the <see cref="ListModelsResponseDataItem" /> class.
        /// </summary>
        /// <param name="modelId">
        /// 复合模型标识（builtin:&lt;id&gt; / custom:&lt;id&gt;）<br/>
        /// Example: custom:123
        /// </param>
        /// <param name="source">
        /// 模型来源<br/>
        /// Example: custom
        /// </param>
        /// <param name="displayName">
        /// 模型展示名称<br/>
        /// Example: My GPT-4
        /// </param>
        /// <param name="provider">
        /// 模型供应商<br/>
        /// Example: openai
        /// </param>
        /// <param name="enabled">
        /// 是否启用<br/>
        /// Example: true
        /// </param>
        /// <param name="scope">
        /// 作用范围（全员 / 指定白名单）<br/>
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
        public ListModelsResponseDataItem(
            string? modelId,
            global::WorkBuddy.Admin.ListModelsResponseDataItemSource? source,
            string? displayName,
            string? provider,
            bool? enabled,
            global::WorkBuddy.Admin.ListModelsResponseDataItemScope? scope,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.ModelId = modelId;
            this.Source = source;
            this.DisplayName = displayName;
            this.Provider = provider;
            this.Enabled = enabled;
            this.Scope = scope;
            this.UserIds = userIds;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListModelsResponseDataItem" /> class.
        /// </summary>
        public ListModelsResponseDataItem()
        {
        }

    }
}