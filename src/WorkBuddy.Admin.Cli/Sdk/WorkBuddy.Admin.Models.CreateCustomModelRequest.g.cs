
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateCustomModelRequest
    {
        /// <summary>
        /// 展示名称，1~100 字符<br/>
        /// Example: My GPT-4
        /// </summary>
        /// <example>My GPT-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// 模型厂商（如 openai / azure / other）<br/>
        /// Example: openai
        /// </summary>
        /// <example>openai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        /// 推理服务基地址<br/>
        /// Example: https://api.openai.com/v1
        /// </summary>
        /// <example>https://api.openai.com/v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseUrl { get; set; }

        /// <summary>
        /// 模型访问凭据（明文传入，服务端持久化）<br/>
        /// Example: sk-xxxxxxxxxxxxxxxx
        /// </summary>
        /// <example>sk-xxxxxxxxxxxxxxxx</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKey")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ApiKey { get; set; }

        /// <summary>
        /// 供应商原始模型标识<br/>
        /// Example: gpt-4o
        /// </summary>
        /// <example>gpt-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelName { get; set; }

        /// <summary>
        /// 输入上下文长度<br/>
        /// Example: 128000
        /// </summary>
        /// <example>128000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextLength")]
        public int? ContextLength { get; set; }

        /// <summary>
        /// 该模型是否支持图片输入（多模态），缺省 false<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("supportsImages")]
        public bool? SupportsImages { get; set; }

        /// <summary>
        /// 是否立即启用<br/>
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.CreateCustomModelRequestScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.CreateCustomModelRequestScope Scope { get; set; }

        /// <summary>
        /// 可见用户 UUID 列表（Scope=specified 时生效）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 可见部门 ID 列表（Scope=specified 时生效）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCustomModelRequest" /> class.
        /// </summary>
        /// <param name="displayName">
        /// 展示名称，1~100 字符<br/>
        /// Example: My GPT-4
        /// </param>
        /// <param name="provider">
        /// 模型厂商（如 openai / azure / other）<br/>
        /// Example: openai
        /// </param>
        /// <param name="baseUrl">
        /// 推理服务基地址<br/>
        /// Example: https://api.openai.com/v1
        /// </param>
        /// <param name="apiKey">
        /// 模型访问凭据（明文传入，服务端持久化）<br/>
        /// Example: sk-xxxxxxxxxxxxxxxx
        /// </param>
        /// <param name="modelName">
        /// 供应商原始模型标识<br/>
        /// Example: gpt-4o
        /// </param>
        /// <param name="scope">
        /// 可见范围<br/>
        /// Example: all
        /// </param>
        /// <param name="contextLength">
        /// 输入上下文长度<br/>
        /// Example: 128000
        /// </param>
        /// <param name="supportsImages">
        /// 该模型是否支持图片输入（多模态），缺省 false<br/>
        /// Example: false
        /// </param>
        /// <param name="enabled">
        /// 是否立即启用<br/>
        /// Example: true
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时生效）
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时生效）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateCustomModelRequest(
            string displayName,
            string provider,
            string baseUrl,
            string apiKey,
            string modelName,
            global::WorkBuddy.Admin.CreateCustomModelRequestScope scope,
            int? contextLength,
            bool? supportsImages,
            bool? enabled,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.BaseUrl = baseUrl ?? throw new global::System.ArgumentNullException(nameof(baseUrl));
            this.ApiKey = apiKey ?? throw new global::System.ArgumentNullException(nameof(apiKey));
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.ContextLength = contextLength;
            this.SupportsImages = supportsImages;
            this.Enabled = enabled;
            this.Scope = scope;
            this.UserIds = userIds;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCustomModelRequest" /> class.
        /// </summary>
        public CreateCustomModelRequest()
        {
        }

    }
}