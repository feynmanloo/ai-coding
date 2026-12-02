
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListExpertsResponseDataItemVisibilitySummary
    {
        /// <summary>
        /// Example: scope_list
        /// </summary>
        /// <example>scope_list</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ListExpertsResponseDataItemVisibilitySummaryTypeJsonConverter))]
        public global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType? Type { get; set; }

        /// <summary>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public int? Members { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        public int? Groups { get; set; }

        /// <summary>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("depts")]
        public int? Depts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExpertsResponseDataItemVisibilitySummary" /> class.
        /// </summary>
        /// <param name="type">
        /// Example: scope_list
        /// </param>
        /// <param name="members">
        /// Example: 2
        /// </param>
        /// <param name="groups">
        /// Example: 1
        /// </param>
        /// <param name="depts">
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListExpertsResponseDataItemVisibilitySummary(
            global::WorkBuddy.Admin.ListExpertsResponseDataItemVisibilitySummaryType? type,
            int? members,
            int? groups,
            int? depts)
        {
            this.Type = type;
            this.Members = members;
            this.Groups = groups;
            this.Depts = depts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExpertsResponseDataItemVisibilitySummary" /> class.
        /// </summary>
        public ListExpertsResponseDataItemVisibilitySummary()
        {
        }

    }
}