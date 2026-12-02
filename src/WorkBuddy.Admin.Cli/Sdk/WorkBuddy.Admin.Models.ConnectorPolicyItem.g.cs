
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorPolicyItem
    {
        /// <summary>
        /// 连接器标识（内置为 connectorId，自建为 registry name）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("itemName")]
        public string? ItemName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicyItem" /> class.
        /// </summary>
        /// <param name="connectorRef">
        /// 连接器标识（内置为 connectorId，自建为 registry name）
        /// </param>
        /// <param name="itemName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorPolicyItem(
            string connectorRef,
            string? itemName)
        {
            this.ConnectorRef = connectorRef ?? throw new global::System.ArgumentNullException(nameof(connectorRef));
            this.ItemName = itemName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicyItem" /> class.
        /// </summary>
        public ConnectorPolicyItem()
        {
        }

    }
}