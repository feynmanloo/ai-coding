
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteExpertResponseDataOrphanPolicie
    {
        /// <summary>
        /// Example: 9
        /// </summary>
        /// <example>9</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyId")]
        public long? PolicyId { get; set; }

        /// <summary>
        /// Example: 新人下发
        /// </summary>
        /// <example>新人下发</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("policyName")]
        public string? PolicyName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteExpertResponseDataOrphanPolicie" /> class.
        /// </summary>
        /// <param name="policyId">
        /// Example: 9
        /// </param>
        /// <param name="policyName">
        /// Example: 新人下发
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteExpertResponseDataOrphanPolicie(
            long? policyId,
            string? policyName)
        {
            this.PolicyId = policyId;
            this.PolicyName = policyName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteExpertResponseDataOrphanPolicie" /> class.
        /// </summary>
        public DeleteExpertResponseDataOrphanPolicie()
        {
        }

    }
}