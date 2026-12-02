
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListConnectorsResponseDataItem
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
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemSourceJsonConverter))]
        public global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource? Source { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListConnectorsResponseDataItemStatusJsonConverter))]
        public global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authType")]
        public string? AuthType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform")]
        public string? Platform { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        public string? Endpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcpEnabled")]
        public bool? McpEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        public global::WorkBuddy.Admin.ConnectorVisibilitySummary? Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListConnectorsResponseDataItem" /> class.
        /// </summary>
        /// <param name="connectorRef">
        /// Example: enterprise_my_crm
        /// </param>
        /// <param name="source"></param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="status"></param>
        /// <param name="enabled"></param>
        /// <param name="authType"></param>
        /// <param name="platform"></param>
        /// <param name="version"></param>
        /// <param name="endpoint"></param>
        /// <param name="mcpEnabled"></param>
        /// <param name="visibility"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListConnectorsResponseDataItem(
            string? connectorRef,
            global::WorkBuddy.Admin.ListConnectorsResponseDataItemSource? source,
            string? name,
            string? displayName,
            string? description,
            global::WorkBuddy.Admin.ListConnectorsResponseDataItemStatus? status,
            bool? enabled,
            string? authType,
            string? platform,
            string? version,
            string? endpoint,
            bool? mcpEnabled,
            global::WorkBuddy.Admin.ConnectorVisibilitySummary? visibility)
        {
            this.ConnectorRef = connectorRef;
            this.Source = source;
            this.Name = name;
            this.DisplayName = displayName;
            this.Description = description;
            this.Status = status;
            this.Enabled = enabled;
            this.AuthType = authType;
            this.Platform = platform;
            this.Version = version;
            this.Endpoint = endpoint;
            this.McpEnabled = mcpEnabled;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListConnectorsResponseDataItem" /> class.
        /// </summary>
        public ListConnectorsResponseDataItem()
        {
        }

    }
}