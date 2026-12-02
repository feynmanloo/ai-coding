
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorGatewayInput
    {
        /// <summary>
        /// 为空时默认使用连接器 name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moduleName")]
        public string? ModuleName { get; set; }

        /// <summary>
        /// Example: api.example.com
        /// </summary>
        /// <example>api.example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("upstreamHost")]
        public string? UpstreamHost { get; set; }

        /// <summary>
        /// Example: https
        /// </summary>
        /// <example>https</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("proto")]
        public string? Proto { get; set; }

        /// <summary>
        /// Example: /api/v3
        /// </summary>
        /// <example>/api/v3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pathPrefix")]
        public string? PathPrefix { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorGatewayInput" /> class.
        /// </summary>
        /// <param name="moduleName">
        /// 为空时默认使用连接器 name
        /// </param>
        /// <param name="upstreamHost">
        /// Example: api.example.com
        /// </param>
        /// <param name="proto">
        /// Example: https
        /// </param>
        /// <param name="pathPrefix">
        /// Example: /api/v3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorGatewayInput(
            string? moduleName,
            string? upstreamHost,
            string? proto,
            string? pathPrefix)
        {
            this.ModuleName = moduleName;
            this.UpstreamHost = upstreamHost;
            this.Proto = proto;
            this.PathPrefix = pathPrefix;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorGatewayInput" /> class.
        /// </summary>
        public ConnectorGatewayInput()
        {
        }

    }
}