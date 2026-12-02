
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
    /// </summary>
    public sealed partial class ConnectorCredentialInput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        /// OAuth2 Client Secret，只写不读
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientSecret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizeUrl")]
        public string? AuthorizeUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenUrl")]
        public string? TokenUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public string? Scopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirectUrl")]
        public string? RedirectUrl { get; set; }

        /// <summary>
        /// API Key，只写不读
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKey")]
        public string? ApiKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKeyHeaderName")]
        public string? ApiKeyHeaderName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKeyKeyPrefix")]
        public string? ApiKeyKeyPrefix { get; set; }

        /// <summary>
        /// 静态 Bearer Token，只写不读
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bearerToken")]
        public string? BearerToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorCredentialInput" /> class.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientSecret">
        /// OAuth2 Client Secret，只写不读
        /// </param>
        /// <param name="authorizeUrl"></param>
        /// <param name="tokenUrl"></param>
        /// <param name="scopes"></param>
        /// <param name="redirectUrl"></param>
        /// <param name="apiKey">
        /// API Key，只写不读
        /// </param>
        /// <param name="apiKeyHeaderName"></param>
        /// <param name="apiKeyKeyPrefix"></param>
        /// <param name="bearerToken">
        /// 静态 Bearer Token，只写不读
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorCredentialInput(
            string? clientId,
            string? clientSecret,
            string? authorizeUrl,
            string? tokenUrl,
            string? scopes,
            string? redirectUrl,
            string? apiKey,
            string? apiKeyHeaderName,
            string? apiKeyKeyPrefix,
            string? bearerToken)
        {
            this.ClientId = clientId;
            this.ClientSecret = clientSecret;
            this.AuthorizeUrl = authorizeUrl;
            this.TokenUrl = tokenUrl;
            this.Scopes = scopes;
            this.RedirectUrl = redirectUrl;
            this.ApiKey = apiKey;
            this.ApiKeyHeaderName = apiKeyHeaderName;
            this.ApiKeyKeyPrefix = apiKeyKeyPrefix;
            this.BearerToken = bearerToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorCredentialInput" /> class.
        /// </summary>
        public ConnectorCredentialInput()
        {
        }

    }
}