
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateConnectorRequest
    {
        /// <summary>
        /// Example: my_crm
        /// </summary>
        /// <example>my_crm</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("iconUrl")]
        public string? IconUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public string? Prompt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.CreateConnectorRequestAuthTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.CreateConnectorRequestAuthType AuthType { get; set; }

        /// <summary>
        /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public global::WorkBuddy.Admin.ConnectorCredentialInput? Credential { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp")]
        public global::WorkBuddy.Admin.ConnectorMCPInput? Mcp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway")]
        public global::WorkBuddy.Admin.ConnectorGatewayInput? Gateway { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Example: my_crm
        /// </param>
        /// <param name="authType"></param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="iconUrl"></param>
        /// <param name="prompt"></param>
        /// <param name="credential">
        /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
        /// </param>
        /// <param name="mcp"></param>
        /// <param name="gateway"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateConnectorRequest(
            string name,
            global::WorkBuddy.Admin.CreateConnectorRequestAuthType authType,
            string? displayName,
            string? description,
            string? iconUrl,
            string? prompt,
            global::WorkBuddy.Admin.ConnectorCredentialInput? credential,
            global::WorkBuddy.Admin.ConnectorMCPInput? mcp,
            global::WorkBuddy.Admin.ConnectorGatewayInput? gateway)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName;
            this.Description = description;
            this.IconUrl = iconUrl;
            this.Prompt = prompt;
            this.AuthType = authType;
            this.Credential = credential;
            this.Mcp = mcp;
            this.Gateway = gateway;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorRequest" /> class.
        /// </summary>
        public CreateConnectorRequest()
        {
        }

    }
}