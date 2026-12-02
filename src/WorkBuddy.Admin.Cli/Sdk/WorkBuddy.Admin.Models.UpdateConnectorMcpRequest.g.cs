
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateConnectorMcpRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ConnectorMCPInput Mcp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorMcpRequest" /> class.
        /// </summary>
        /// <param name="mcp"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateConnectorMcpRequest(
            global::WorkBuddy.Admin.ConnectorMCPInput mcp)
        {
            this.Mcp = mcp ?? throw new global::System.ArgumentNullException(nameof(mcp));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorMcpRequest" /> class.
        /// </summary>
        public UpdateConnectorMcpRequest()
        {
        }

    }
}