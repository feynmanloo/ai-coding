
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorMCPInput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ConnectorMCPInputTransportJsonConverter))]
        public global::WorkBuddy.Admin.ConnectorMCPInputTransport? Transport { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorMCPInput" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="serverName"></param>
        /// <param name="path"></param>
        /// <param name="transport"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorMCPInput(
            bool enabled,
            string? serverName,
            string? path,
            global::WorkBuddy.Admin.ConnectorMCPInputTransport? transport)
        {
            this.Enabled = enabled;
            this.ServerName = serverName;
            this.Path = path;
            this.Transport = transport;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorMCPInput" /> class.
        /// </summary>
        public ConnectorMCPInput()
        {
        }

    }
}