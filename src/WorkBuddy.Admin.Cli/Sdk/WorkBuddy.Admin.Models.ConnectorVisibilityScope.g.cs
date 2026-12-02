
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorVisibilityScope
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilityScopeScopeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType ScopeType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeId")]
        public string? ScopeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeName")]
        public string? ScopeName { get; set; }

        /// <summary>
        /// 企微融合 union_id（可选）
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorVisibilityScope" /> class.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="scopeId"></param>
        /// <param name="scopeName"></param>
        /// <param name="unionId">
        /// 企微融合 union_id（可选）
        /// </param>
        /// <param name="openUserId"></param>
        /// <param name="openPartyId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorVisibilityScope(
            global::WorkBuddy.Admin.ConnectorVisibilityScopeScopeType scopeType,
            string? scopeId,
            string? scopeName,
            string? unionId,
            string? openUserId,
            string? openPartyId)
        {
            this.ScopeType = scopeType;
            this.ScopeId = scopeId;
            this.ScopeName = scopeName;
            this.UnionId = unionId;
            this.OpenUserId = openUserId;
            this.OpenPartyId = openPartyId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorVisibilityScope" /> class.
        /// </summary>
        public ConnectorVisibilityScope()
        {
        }

    }
}