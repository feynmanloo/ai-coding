
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateConnectorResponseData
    {
        /// <summary>
        /// Example: enterprise_my_crm
        /// </summary>
        /// <example>enterprise_my_crm</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        public string? ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Example: active
        /// </summary>
        /// <example>active</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorResponseData" /> class.
        /// </summary>
        /// <param name="connectorRef">
        /// Example: enterprise_my_crm
        /// </param>
        /// <param name="name"></param>
        /// <param name="status">
        /// Example: active
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateConnectorResponseData(
            string? connectorRef,
            string? name,
            string? status)
        {
            this.ConnectorRef = connectorRef;
            this.Name = name;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConnectorResponseData" /> class.
        /// </summary>
        public CreateConnectorResponseData()
        {
        }

    }
}