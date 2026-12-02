
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetConnectorResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        public string? ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("authType")]
        public string? AuthType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcpEnabled")]
        public bool? McpEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// 认证配置只读视图，敏感值固定脱敏为 `********`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public global::WorkBuddy.Admin.ConnectorCredential? Credential { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp")]
        public global::WorkBuddy.Admin.ConnectorMCPConfig? Mcp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway")]
        public global::WorkBuddy.Admin.ConnectorGatewayConfig? Gateway { get; set; }

        /// <summary>
        /// 连接器原始配置（凭据已脱敏，嵌套字段沿用服务端 schema）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public object? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetConnectorResponseData" /> class.
        /// </summary>
        /// <param name="connectorRef"></param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="authType"></param>
        /// <param name="status"></param>
        /// <param name="enabled"></param>
        /// <param name="mcpEnabled"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="credential">
        /// 认证配置只读视图，敏感值固定脱敏为 `********`。
        /// </param>
        /// <param name="mcp"></param>
        /// <param name="gateway"></param>
        /// <param name="data">
        /// 连接器原始配置（凭据已脱敏，嵌套字段沿用服务端 schema）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetConnectorResponseData(
            string? connectorRef,
            string? name,
            string? displayName,
            string? description,
            string? authType,
            string? status,
            bool? enabled,
            bool? mcpEnabled,
            string? createdAt,
            string? updatedAt,
            global::WorkBuddy.Admin.ConnectorCredential? credential,
            global::WorkBuddy.Admin.ConnectorMCPConfig? mcp,
            global::WorkBuddy.Admin.ConnectorGatewayConfig? gateway,
            object? data)
        {
            this.ConnectorRef = connectorRef;
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.AuthType = authType;
            this.Status = status;
            this.Enabled = enabled;
            this.McpEnabled = mcpEnabled;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Credential = credential;
            this.Mcp = mcp;
            this.Gateway = gateway;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetConnectorResponseData" /> class.
        /// </summary>
        public GetConnectorResponseData()
        {
        }

    }
}