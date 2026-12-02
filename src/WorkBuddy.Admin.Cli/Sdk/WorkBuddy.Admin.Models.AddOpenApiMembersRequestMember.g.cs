
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddOpenApiMembersRequestMember
    {
        /// <summary>
        /// Example: alice
        /// </summary>
        /// <example>alice</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Username { get; set; }

        /// <summary>
        /// Example: alice@example.com
        /// </summary>
        /// <example>alice@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// Example: Alice
        /// </summary>
        /// <example>Alice</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        /// <summary>
        /// Example: Wang
        /// </summary>
        /// <example>Wang</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        /// <summary>
        /// Example: Tencent@2026
        /// </summary>
        /// <example>Tencent@2026</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("initialPassword")]
        public string? InitialPassword { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersRequestMember" /> class.
        /// </summary>
        /// <param name="username">
        /// Example: alice
        /// </param>
        /// <param name="email">
        /// Example: alice@example.com
        /// </param>
        /// <param name="firstName">
        /// Example: Alice
        /// </param>
        /// <param name="lastName">
        /// Example: Wang
        /// </param>
        /// <param name="initialPassword">
        /// Example: Tencent@2026
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddOpenApiMembersRequestMember(
            string username,
            string email,
            string? firstName,
            string? lastName,
            string? initialPassword)
        {
            this.Username = username ?? throw new global::System.ArgumentNullException(nameof(username));
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.FirstName = firstName;
            this.LastName = lastName;
            this.InitialPassword = initialPassword;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersRequestMember" /> class.
        /// </summary>
        public AddOpenApiMembersRequestMember()
        {
        }

    }
}