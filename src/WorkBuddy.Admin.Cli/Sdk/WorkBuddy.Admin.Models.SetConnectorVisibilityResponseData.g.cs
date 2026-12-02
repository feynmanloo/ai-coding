
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetConnectorVisibilityResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        public string? ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibilityType")]
        public string? VisibilityType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetConnectorVisibilityResponseData" /> class.
        /// </summary>
        /// <param name="connectorRef"></param>
        /// <param name="source"></param>
        /// <param name="visibilityType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetConnectorVisibilityResponseData(
            string? connectorRef,
            string? source,
            string? visibilityType)
        {
            this.ConnectorRef = connectorRef;
            this.Source = source;
            this.VisibilityType = visibilityType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetConnectorVisibilityResponseData" /> class.
        /// </summary>
        public SetConnectorVisibilityResponseData()
        {
        }

    }
}