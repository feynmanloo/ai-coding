
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetSkillVisibilityResponseData
    {
        /// <summary>
        /// Example: sk-123
        /// </summary>
        /// <example>sk-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillId")]
        public string? SkillId { get; set; }

        /// <summary>
        /// Example: scope_list
        /// </summary>
        /// <example>scope_list</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetSkillVisibilityResponseDataTypeJsonConverter))]
        public global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetSkillVisibilityResponseDataScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSkillVisibilityResponseData" /> class.
        /// </summary>
        /// <param name="skillId">
        /// Example: sk-123
        /// </param>
        /// <param name="type">
        /// Example: scope_list
        /// </param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSkillVisibilityResponseData(
            string? skillId,
            global::WorkBuddy.Admin.GetSkillVisibilityResponseDataType? type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetSkillVisibilityResponseDataScope>? scopes)
        {
            this.SkillId = skillId;
            this.Type = type;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSkillVisibilityResponseData" /> class.
        /// </summary>
        public GetSkillVisibilityResponseData()
        {
        }

    }
}