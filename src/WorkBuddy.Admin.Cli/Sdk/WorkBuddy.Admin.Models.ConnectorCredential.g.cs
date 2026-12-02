
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 认证配置只读视图，敏感值固定脱敏为 `********`。
    /// </summary>
    public sealed partial class ConnectorCredential
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authType")]
        public string? AuthType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        /// Example: ********
        /// </summary>
        /// <example>********</example>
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
        /// Example: ********
        /// </summary>
        /// <example>********</example>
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
        /// Example: ********
        /// </summary>
        /// <example>********</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("bearerToken")]
        public string? BearerToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secretMasked")]
        public bool? SecretMasked { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorCredential" /> class.
        /// </summary>
        /// <param name="authType"></param>
        /// <param name="clientId"></param>
        /// <param name="clientSecret">
        /// Example: ********
        /// </param>
        /// <param name="authorizeUrl"></param>
        /// <param name="tokenUrl"></param>
        /// <param name="scopes"></param>
        /// <param name="redirectUrl"></param>
        /// <param name="apiKey">
        /// Example: ********
        /// </param>
        /// <param name="apiKeyHeaderName"></param>
        /// <param name="apiKeyKeyPrefix"></param>
        /// <param name="bearerToken">
        /// Example: ********
        /// </param>
        /// <param name="secretMasked"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorCredential(
            string? authType,
            string? clientId,
            string? clientSecret,
            string? authorizeUrl,
            string? tokenUrl,
            string? scopes,
            string? redirectUrl,
            string? apiKey,
            string? apiKeyHeaderName,
            string? apiKeyKeyPrefix,
            string? bearerToken,
            bool? secretMasked)
        {
            this.AuthType = authType;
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
            this.SecretMasked = secretMasked;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorCredential" /> class.
        /// </summary>
        public ConnectorCredential()
        {
        }

    }
}