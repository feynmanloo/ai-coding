
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddOpenApiMembersResponseDataSuccessListItem
    {
        /// <summary>
        /// Example: alice
        /// </summary>
        /// <example>alice</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("licenseGranted")]
        public bool? LicenseGranted { get; set; }

        /// <summary>
        /// Example: a3f5...e7c1 (32B hex)
        /// </summary>
        /// <example>a3f5...e7c1 (32B hex)</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("initialPassword")]
        public string? InitialPassword { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseDataSuccessListItem" /> class.
        /// </summary>
        /// <param name="username">
        /// Example: alice
        /// </param>
        /// <param name="userId">
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="licenseGranted">
        /// Example: true
        /// </param>
        /// <param name="initialPassword">
        /// Example: a3f5...e7c1 (32B hex)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddOpenApiMembersResponseDataSuccessListItem(
            string? username,
            string? userId,
            bool? licenseGranted,
            string? initialPassword)
        {
            this.Username = username;
            this.UserId = userId;
            this.LicenseGranted = licenseGranted;
            this.InitialPassword = initialPassword;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseDataSuccessListItem" /> class.
        /// </summary>
        public AddOpenApiMembersResponseDataSuccessListItem()
        {
        }

    }
}