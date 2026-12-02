
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorGatewayConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moduleName")]
        public string? ModuleName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorName")]
        public string? ConnectorName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upstreamHost")]
        public string? UpstreamHost { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pathPrefix")]
        public string? PathPrefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        /// 服务端解析出的完整配置
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raw")]
        public object? Raw { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorGatewayConfig" /> class.
        /// </summary>
        /// <param name="moduleName"></param>
        /// <param name="connectorName"></param>
        /// <param name="upstreamHost"></param>
        /// <param name="pathPrefix"></param>
        /// <param name="version"></param>
        /// <param name="raw">
        /// 服务端解析出的完整配置
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorGatewayConfig(
            string? moduleName,
            string? connectorName,
            string? upstreamHost,
            string? pathPrefix,
            long? version,
            object? raw)
        {
            this.ModuleName = moduleName;
            this.ConnectorName = connectorName;
            this.UpstreamHost = upstreamHost;
            this.PathPrefix = pathPrefix;
            this.Version = version;
            this.Raw = raw;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorGatewayConfig" /> class.
        /// </summary>
        public ConnectorGatewayConfig()
        {
        }

    }
}