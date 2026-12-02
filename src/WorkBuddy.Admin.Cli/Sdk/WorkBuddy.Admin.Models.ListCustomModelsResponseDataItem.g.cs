
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListCustomModelsResponseDataItem
    {
        /// <summary>
        /// 自定义模型 ID<br/>
        /// Example: 123
        /// </summary>
        /// <example>123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        /// 展示名称<br/>
        /// Example: My GPT-4
        /// </summary>
        /// <example>My GPT-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 模型厂商<br/>
        /// Example: openai
        /// </summary>
        /// <example>openai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// 推理服务基地址<br/>
        /// Example: https://api.openai.com/v1
        /// </summary>
        /// <example>https://api.openai.com/v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseUrl")]
        public string? BaseUrl { get; set; }

        /// <summary>
        /// 输入上下文长度<br/>
        /// Example: 128000
        /// </summary>
        /// <example>128000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextLength")]
        public int? ContextLength { get; set; }

        /// <summary>
        /// 是否支持图片输入（多模态）<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("supportsImages")]
        public bool? SupportsImages { get; set; }

        /// <summary>
        /// 是否启用<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// 可见范围<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListCustomModelsResponseDataItemScopeJsonConverter))]
        public global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope? Scope { get; set; }

        /// <summary>
        /// 可见用户 UUID 列表（Scope=specified 时返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 可见部门 ID 列表（Scope=specified 时返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// 创建时间，RFC3339 格式<br/>
        /// Example: 2026-04-30T16:36:52+08:00
        /// </summary>
        /// <example>2026-04-30T16:36:52+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCustomModelsResponseDataItem" /> class.
        /// </summary>
        /// <param name="modelId">
        /// 自定义模型 ID<br/>
        /// Example: 123
        /// </param>
        /// <param name="displayName">
        /// 展示名称<br/>
        /// Example: My GPT-4
        /// </param>
        /// <param name="provider">
        /// 模型厂商<br/>
        /// Example: openai
        /// </param>
        /// <param name="baseUrl">
        /// 推理服务基地址<br/>
        /// Example: https://api.openai.com/v1
        /// </param>
        /// <param name="contextLength">
        /// 输入上下文长度<br/>
        /// Example: 128000
        /// </param>
        /// <param name="supportsImages">
        /// 是否支持图片输入（多模态）<br/>
        /// Example: false
        /// </param>
        /// <param name="enabled">
        /// 是否启用<br/>
        /// Example: true
        /// </param>
        /// <param name="scope">
        /// 可见范围<br/>
        /// Example: all
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时返回）
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时返回）
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，RFC3339 格式<br/>
        /// Example: 2026-04-30T16:36:52+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCustomModelsResponseDataItem(
            string? modelId,
            string? displayName,
            string? provider,
            string? baseUrl,
            int? contextLength,
            bool? supportsImages,
            bool? enabled,
            global::WorkBuddy.Admin.ListCustomModelsResponseDataItemScope? scope,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? groupIds,
            string? createdAt)
        {
            this.ModelId = modelId;
            this.DisplayName = displayName;
            this.Provider = provider;
            this.BaseUrl = baseUrl;
            this.ContextLength = contextLength;
            this.SupportsImages = supportsImages;
            this.Enabled = enabled;
            this.Scope = scope;
            this.UserIds = userIds;
            this.GroupIds = groupIds;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCustomModelsResponseDataItem" /> class.
        /// </summary>
        public ListCustomModelsResponseDataItem()
        {
        }

    }
}