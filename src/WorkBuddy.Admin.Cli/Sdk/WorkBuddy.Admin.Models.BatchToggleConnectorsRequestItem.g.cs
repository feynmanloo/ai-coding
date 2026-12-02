
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchToggleConnectorsRequestItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.BatchToggleConnectorsRequestItemSourceJsonConverter))]
        public global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource? Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchToggleConnectorsRequestItem" /> class.
        /// </summary>
        /// <param name="connectorRef"></param>
        /// <param name="source"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchToggleConnectorsRequestItem(
            string connectorRef,
            global::WorkBuddy.Admin.BatchToggleConnectorsRequestItemSource? source)
        {
            this.ConnectorRef = connectorRef ?? throw new global::System.ArgumentNullException(nameof(connectorRef));
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchToggleConnectorsRequestItem" /> class.
        /// </summary>
        public BatchToggleConnectorsRequestItem()
        {
        }

    }
}