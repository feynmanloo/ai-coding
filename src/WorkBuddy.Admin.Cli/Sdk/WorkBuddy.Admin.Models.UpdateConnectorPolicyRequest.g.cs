
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateConnectorPolicyRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UpdateConnectorPolicyRequestPolicyTypeJsonConverter))]
        public global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType? PolicyType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem>? Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorPolicyRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="policyType"></param>
        /// <param name="items"></param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateConnectorPolicyRequest(
            string? name,
            global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType? policyType,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem>? items,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope>? scopes)
        {
            this.Name = name;
            this.PolicyType = policyType;
            this.Items = items;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorPolicyRequest" /> class.
        /// </summary>
        public UpdateConnectorPolicyRequest()
        {
        }

    }
}