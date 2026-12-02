
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddOpenApiMembersRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersRequestMember> Members { get; set; }

        /// <summary>
        /// Default Value: false<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("grantLicense")]
        public bool? GrantLicense { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersRequest" /> class.
        /// </summary>
        /// <param name="members"></param>
        /// <param name="grantLicense">
        /// Default Value: false<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddOpenApiMembersRequest(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersRequestMember> members,
            bool? grantLicense)
        {
            this.Members = members ?? throw new global::System.ArgumentNullException(nameof(members));
            this.GrantLicense = grantLicense;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersRequest" /> class.
        /// </summary>
        public AddOpenApiMembersRequest()
        {
        }

    }
}