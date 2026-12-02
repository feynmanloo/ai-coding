
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetSkillVisibilityRequestScope
    {
        /// <summary>
        /// Example: department
        /// </summary>
        /// <example>department</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.SetSkillVisibilityRequestScopeScopeTypeJsonConverter))]
        public global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType? ScopeType { get; set; }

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
        /// Initializes a new instance of the <see cref="SetSkillVisibilityRequestScope" /> class.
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
        public SetSkillVisibilityRequestScope(
            global::WorkBuddy.Admin.SetSkillVisibilityRequestScopeScopeType? scopeType,
            string? scopeId,
            string? scopeName)
        {
            this.ScopeType = scopeType;
            this.ScopeId = scopeId;
            this.ScopeName = scopeName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetSkillVisibilityRequestScope" /> class.
        /// </summary>
        public SetSkillVisibilityRequestScope()
        {
        }

    }
}