
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetConnectorVisibilityRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibilityType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.SetConnectorVisibilityRequestVisibilityTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType VisibilityType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetConnectorVisibilityRequest" /> class.
        /// </summary>
        /// <param name="visibilityType"></param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetConnectorVisibilityRequest(
            global::WorkBuddy.Admin.SetConnectorVisibilityRequestVisibilityType visibilityType,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>? scopes)
        {
            this.VisibilityType = visibilityType;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetConnectorVisibilityRequest" /> class.
        /// </summary>
        public SetConnectorVisibilityRequest()
        {
        }

    }
}