
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetExpertVisibilityRequestScope
    {
        /// <summary>
        /// Example: department
        /// </summary>
        /// <example>department</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestScopeScopeTypeJsonConverter))]
        public global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType? ScopeType { get; set; }

        /// <summary>
        /// Example: d1
        /// </summary>
        /// <example>d1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeId")]
        public string? ScopeId { get; set; }

        /// <summary>
        /// Example: 研发部
        /// </summary>
        /// <example>研发部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeName")]
        public string? ScopeName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetExpertVisibilityRequestScope" /> class.
        /// </summary>
        /// <param name="scopeType">
        /// Example: department
        /// </param>
        /// <param name="scopeId">
        /// Example: d1
        /// </param>
        /// <param name="scopeName">
        /// Example: 研发部
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetExpertVisibilityRequestScope(
            global::WorkBuddy.Admin.SetExpertVisibilityRequestScopeScopeType? scopeType,
            string? scopeId,
            string? scopeName)
        {
            this.ScopeType = scopeType;
            this.ScopeId = scopeId;
            this.ScopeName = scopeName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetExpertVisibilityRequestScope" /> class.
        /// </summary>
        public SetExpertVisibilityRequestScope()
        {
        }

    }
}