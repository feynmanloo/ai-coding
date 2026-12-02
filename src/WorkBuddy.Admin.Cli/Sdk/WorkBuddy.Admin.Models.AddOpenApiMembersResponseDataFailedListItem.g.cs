
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddOpenApiMembersResponseDataFailedListItem
    {
        /// <summary>
        /// Example: bob
        /// </summary>
        /// <example>bob</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Example: ACCOUNT_EXISTS
        /// </summary>
        /// <example>ACCOUNT_EXISTS</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.AddOpenApiMembersResponseDataFailedListItemCodeJsonConverter))]
        public global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode? Code { get; set; }

        /// <summary>
        /// Example: username or email already exists in keycloak realm
        /// </summary>
        /// <example>username or email already exists in keycloak realm</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseDataFailedListItem" /> class.
        /// </summary>
        /// <param name="username">
        /// Example: bob
        /// </param>
        /// <param name="code">
        /// Example: ACCOUNT_EXISTS
        /// </param>
        /// <param name="reason">
        /// Example: username or email already exists in keycloak realm
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddOpenApiMembersResponseDataFailedListItem(
            string? username,
            global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItemCode? code,
            string? reason)
        {
            this.Username = username;
            this.Code = code;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseDataFailedListItem" /> class.
        /// </summary>
        public AddOpenApiMembersResponseDataFailedListItem()
        {
        }

    }
}