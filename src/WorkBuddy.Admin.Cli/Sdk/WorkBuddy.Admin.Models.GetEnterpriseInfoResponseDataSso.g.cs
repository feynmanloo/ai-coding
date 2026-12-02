
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseInfoResponseDataSso
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        public string? Domain { get; set; }

        /// <summary>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("domainModifiedTimes")]
        public int? DomainModifiedTimes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseDataSso" /> class.
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="domainModifiedTimes">
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseInfoResponseDataSso(
            string? domain,
            int? domainModifiedTimes)
        {
            this.Domain = domain;
            this.DomainModifiedTimes = domainModifiedTimes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseDataSso" /> class.
        /// </summary>
        public GetEnterpriseInfoResponseDataSso()
        {
        }

    }
}