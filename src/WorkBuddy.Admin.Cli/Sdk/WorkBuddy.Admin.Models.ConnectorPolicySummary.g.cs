
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorPolicySummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyId")]
        public long? PolicyId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ConnectorPolicySummaryPolicyTypeJsonConverter))]
        public global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType? PolicyType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicySummary" /> class.
        /// </summary>
        /// <param name="policyId"></param>
        /// <param name="name"></param>
        /// <param name="policyType"></param>
        /// <param name="status"></param>
        /// <param name="items"></param>
        /// <param name="scopes"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorPolicySummary(
            long? policyId,
            string? name,
            global::WorkBuddy.Admin.ConnectorPolicySummaryPolicyType? policyType,
            string? status,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyItem>? items,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorPolicyScope>? scopes,
            string? createdAt,
            string? updatedAt)
        {
            this.PolicyId = policyId;
            this.Name = name;
            this.PolicyType = policyType;
            this.Status = status;
            this.Items = items;
            this.Scopes = scopes;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicySummary" /> class.
        /// </summary>
        public ConnectorPolicySummary()
        {
        }

    }
}