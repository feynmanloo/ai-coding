
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetExpertVisibilityRequest
    {
        /// <summary>
        /// Example: scope_list
        /// </summary>
        /// <example>scope_list</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.SetExpertVisibilityRequestTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.SetExpertVisibilityRequestType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.SetExpertVisibilityRequestScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetExpertVisibilityRequest" /> class.
        /// </summary>
        /// <param name="type">
        /// Example: scope_list
        /// </param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetExpertVisibilityRequest(
            global::WorkBuddy.Admin.SetExpertVisibilityRequestType type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.SetExpertVisibilityRequestScope>? scopes)
        {
            this.Type = type;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetExpertVisibilityRequest" /> class.
        /// </summary>
        public SetExpertVisibilityRequest()
        {
        }

    }
}