
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorPolicyScope
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ConnectorPolicyScopeScopeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType ScopeType { get; set; }

        /// <summary>
        /// scopeType=user 时为 userID，可留空改用 oneidAliasId
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeId")]
        public string? ScopeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeName")]
        public string? ScopeName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unionId")]
        public string? UnionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("openUserId")]
        public string? OpenUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("openPartyId")]
        public string? OpenPartyId { get; set; }

        /// <summary>
        /// OneID 企业成员 alias，仅 scopeType=user 可用
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicyScope" /> class.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="scopeId">
        /// scopeType=user 时为 userID，可留空改用 oneidAliasId
        /// </param>
        /// <param name="scopeName"></param>
        /// <param name="unionId"></param>
        /// <param name="openUserId"></param>
        /// <param name="openPartyId"></param>
        /// <param name="oneidAliasId">
        /// OneID 企业成员 alias，仅 scopeType=user 可用
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorPolicyScope(
            global::WorkBuddy.Admin.ConnectorPolicyScopeScopeType scopeType,
            string? scopeId,
            string? scopeName,
            string? unionId,
            string? openUserId,
            string? openPartyId,
            string? oneidAliasId)
        {
            this.ScopeType = scopeType;
            this.ScopeId = scopeId;
            this.ScopeName = scopeName;
            this.UnionId = unionId;
            this.OpenUserId = openUserId;
            this.OpenPartyId = openPartyId;
            this.OneidAliasId = oneidAliasId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorPolicyScope" /> class.
        /// </summary>
        public ConnectorPolicyScope()
        {
        }

    }
}