
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorMCPConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serverName")]
        public string? ServerName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        public string? Transport { get; set; }

        /// <summary>
        /// 由服务端按对客域名现算
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatewayUrl")]
        public string? GatewayUrl { get; set; }

        /// <summary>
        /// 由服务端按对客域名现算
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxUrl")]
        public string? SandboxUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorMCPConfig" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="serverName"></param>
        /// <param name="path"></param>
        /// <param name="transport"></param>
        /// <param name="gatewayUrl">
        /// 由服务端按对客域名现算
        /// </param>
        /// <param name="sandboxUrl">
        /// 由服务端按对客域名现算
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorMCPConfig(
            bool? enabled,
            string? serverName,
            string? path,
            string? transport,
            string? gatewayUrl,
            string? sandboxUrl)
        {
            this.Enabled = enabled;
            this.ServerName = serverName;
            this.Path = path;
            this.Transport = transport;
            this.GatewayUrl = gatewayUrl;
            this.SandboxUrl = sandboxUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorMCPConfig" /> class.
        /// </summary>
        public ConnectorMCPConfig()
        {
        }

    }
}