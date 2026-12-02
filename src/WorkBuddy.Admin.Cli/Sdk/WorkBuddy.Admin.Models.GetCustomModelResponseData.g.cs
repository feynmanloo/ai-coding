
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 自定义模型详情
    /// </summary>
    public sealed partial class GetCustomModelResponseData
    {
        /// <summary>
        /// Example: 123
        /// </summary>
        /// <example>123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelId")]
        public string? ModelId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseUrl")]
        public string? BaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextLength")]
        public int? ContextLength { get; set; }

        /// <summary>
        /// 是否支持图片输入（多模态）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supportsImages")]
        public bool? SupportsImages { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetCustomModelResponseDataScopeJsonConverter))]
        public global::WorkBuddy.Admin.GetCustomModelResponseDataScope? Scope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// 脱敏后的 API Key<br/>
        /// Example: sk-****ABCD
        /// </summary>
        /// <example>sk-****ABCD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKeyMasked")]
        public string? ApiKeyMasked { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCustomModelResponseData" /> class.
        /// </summary>
        /// <param name="modelId">
        /// Example: 123
        /// </param>
        /// <param name="displayName"></param>
        /// <param name="provider"></param>
        /// <param name="baseUrl"></param>
        /// <param name="contextLength"></param>
        /// <param name="supportsImages">
        /// 是否支持图片输入（多模态）
        /// </param>
        /// <param name="enabled"></param>
        /// <param name="scope"></param>
        /// <param name="userIds"></param>
        /// <param name="groupIds"></param>
        /// <param name="createdAt"></param>
        /// <param name="apiKeyMasked">
        /// 脱敏后的 API Key<br/>
        /// Example: sk-****ABCD
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetCustomModelResponseData(
            string? modelId,
            string? displayName,
            string? provider,
            string? baseUrl,
            int? contextLength,
            bool? supportsImages,
            bool? enabled,
            global::WorkBuddy.Admin.GetCustomModelResponseDataScope? scope,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? groupIds,
            string? createdAt,
            string? apiKeyMasked)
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
            this.ApiKeyMasked = apiKeyMasked;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCustomModelResponseData" /> class.
        /// </summary>
        public GetCustomModelResponseData()
        {
        }

    }
}