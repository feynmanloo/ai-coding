
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryConnectorPolicyPermissionRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionRequest" /> class.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="oneidAliasId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryConnectorPolicyPermissionRequest(
            string? userId,
            string? oneidAliasId)
        {
            this.UserId = userId;
            this.OneidAliasId = oneidAliasId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionRequest" /> class.
        /// </summary>
        public QueryConnectorPolicyPermissionRequest()
        {
        }

    }
}