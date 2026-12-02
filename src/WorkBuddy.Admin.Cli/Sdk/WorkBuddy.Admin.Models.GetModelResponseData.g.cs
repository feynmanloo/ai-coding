
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 模型详情
    /// </summary>
    public sealed partial class GetModelResponseData
    {
        /// <summary>
        /// Example: custom:123
        /// </summary>
        /// <example>custom:123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        /// Example: custom
        /// </summary>
        /// <example>custom</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataSourceJsonConverter))]
        public global::WorkBuddy.Admin.GetModelResponseDataSource? Source { get; set; }

        /// <summary>
        /// Example: My GPT-4
        /// </summary>
        /// <example>My GPT-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Example: openai
        /// </summary>
        /// <example>openai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetModelResponseDataScopeJsonConverter))]
        public global::WorkBuddy.Admin.GetModelResponseDataScope? Scope { get; set; }

        /// <summary>
        /// 接入点（仅自定义模型）<br/>
        /// Example: https://api.openai.com/v1
        /// </summary>
        /// <example>https://api.openai.com/v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseUrl")]
        public string? BaseUrl { get; set; }

        /// <summary>
        /// 上下文长度（仅自定义模型）<br/>
        /// Example: 128000
        /// </summary>
        /// <example>128000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextLength")]
        public int? ContextLength { get; set; }

        /// <summary>
        /// 脱敏后的 API Key（仅自定义模型）<br/>
        /// Example: sk****ABCD
        /// </summary>
        /// <example>sk****ABCD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKeyMasked")]
        public string? ApiKeyMasked { get; set; }

        /// <summary>
        /// 创建时间，RFC3339（仅自定义模型）<br/>
        /// Example: 2026-01-01T12:00:00+08:00
        /// </summary>
        /// <example>2026-01-01T12:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelResponseData" /> class.
        /// </summary>
        /// <param name="modelId">
        /// Example: custom:123
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="displayName">
        /// Example: My GPT-4
        /// </param>
        /// <param name="provider">
        /// Example: openai
        /// </param>
        /// <param name="enabled">
        /// Example: true
        /// </param>
        /// <param name="scope">
        /// Example: all
        /// </param>
        /// <param name="baseUrl">
        /// 接入点（仅自定义模型）<br/>
        /// Example: https://api.openai.com/v1
        /// </param>
        /// <param name="contextLength">
        /// 上下文长度（仅自定义模型）<br/>
        /// Example: 128000
        /// </param>
        /// <param name="apiKeyMasked">
        /// 脱敏后的 API Key（仅自定义模型）<br/>
        /// Example: sk****ABCD
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，RFC3339（仅自定义模型）<br/>
        /// Example: 2026-01-01T12:00:00+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelResponseData(
            string? modelId,
            global::WorkBuddy.Admin.GetModelResponseDataSource? source,
            string? displayName,
            string? provider,
            bool? enabled,
            global::WorkBuddy.Admin.GetModelResponseDataScope? scope,
            string? baseUrl,
            int? contextLength,
            string? apiKeyMasked,
            string? createdAt)
        {
            this.ModelId = modelId;
            this.Source = source;
            this.DisplayName = displayName;
            this.Provider = provider;
            this.Enabled = enabled;
            this.Scope = scope;
            this.BaseUrl = baseUrl;
            this.ContextLength = contextLength;
            this.ApiKeyMasked = apiKeyMasked;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelResponseData" /> class.
        /// </summary>
        public GetModelResponseData()
        {
        }

    }
}