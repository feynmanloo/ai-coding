
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateConnectorPolicyResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyId")]
        public long? PolicyId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorPolicyResponseData" /> class.
        /// </summary>
        /// <param name="policyId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateConnectorPolicyResponseData(
            long? policyId)
        {
            this.PolicyId = policyId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorPolicyResponseData" /> class.
        /// </summary>
        public UpdateConnectorPolicyResponseData()
        {
        }

    }
}