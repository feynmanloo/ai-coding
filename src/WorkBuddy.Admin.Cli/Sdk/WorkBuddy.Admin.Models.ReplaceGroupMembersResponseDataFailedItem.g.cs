
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReplaceGroupMembersResponseDataFailedItem
    {
        /// <summary>
        /// Example: unknown_user
        /// </summary>
        /// <example>unknown_user</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// Example: user not found in enterprise
        /// </summary>
        /// <example>user not found in enterprise</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceGroupMembersResponseDataFailedItem" /> class.
        /// </summary>
        /// <param name="userName">
        /// Example: unknown_user
        /// </param>
        /// <param name="reason">
        /// Example: user not found in enterprise
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReplaceGroupMembersResponseDataFailedItem(
            string? userName,
            string? reason)
        {
            this.UserName = userName;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceGroupMembersResponseDataFailedItem" /> class.
        /// </summary>
        public ReplaceGroupMembersResponseDataFailedItem()
        {
        }

    }
}