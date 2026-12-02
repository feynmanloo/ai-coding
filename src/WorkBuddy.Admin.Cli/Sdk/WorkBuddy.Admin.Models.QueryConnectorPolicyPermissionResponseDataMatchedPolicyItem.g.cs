
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyId")]
        public long? PolicyId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyName")]
        public string? PolicyName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyType")]
        public string? PolicyType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("itemRefs")]
        public global::System.Collections.Generic.IList<string>? ItemRefs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem" /> class.
        /// </summary>
        /// <param name="policyId"></param>
        /// <param name="policyName"></param>
        /// <param name="policyType"></param>
        /// <param name="itemRefs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem(
            long? policyId,
            string? policyName,
            string? policyType,
            global::System.Collections.Generic.IList<string>? itemRefs)
        {
            this.PolicyId = policyId;
            this.PolicyName = policyName;
            this.PolicyType = policyType;
            this.ItemRefs = itemRefs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem" /> class.
        /// </summary>
        public QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem()
        {
        }

    }
}