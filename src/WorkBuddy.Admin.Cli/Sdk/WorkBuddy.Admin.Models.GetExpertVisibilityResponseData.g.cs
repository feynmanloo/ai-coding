
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetExpertVisibilityResponseData
    {
        /// <summary>
        /// Example: ex-123
        /// </summary>
        /// <example>ex-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expertId")]
        public string? ExpertId { get; set; }

        /// <summary>
        /// Example: scope_list
        /// </summary>
        /// <example>scope_list</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetExpertVisibilityResponseDataTypeJsonConverter))]
        public global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetExpertVisibilityResponseDataScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetExpertVisibilityResponseData" /> class.
        /// </summary>
        /// <param name="expertId">
        /// Example: ex-123
        /// </param>
        /// <param name="type">
        /// Example: scope_list
        /// </param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetExpertVisibilityResponseData(
            string? expertId,
            global::WorkBuddy.Admin.GetExpertVisibilityResponseDataType? type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetExpertVisibilityResponseDataScope>? scopes)
        {
            this.ExpertId = expertId;
            this.Type = type;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetExpertVisibilityResponseData" /> class.
        /// </summary>
        public GetExpertVisibilityResponseData()
        {
        }

    }
}