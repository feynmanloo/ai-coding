
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConnectorVisibilitySummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ConnectorVisibilitySummaryTypeJsonConverter))]
        public global::WorkBuddy.Admin.ConnectorVisibilitySummaryType? Type { get; set; }

        /// <summary>
        /// 可见成员数
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public int? Members { get; set; }

        /// <summary>
        /// 可见用户组数
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        public int? Groups { get; set; }

        /// <summary>
        /// 可见部门数
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("depts")]
        public int? Depts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>? Scopes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorVisibilitySummary" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="members">
        /// 可见成员数
        /// </param>
        /// <param name="groups">
        /// 可见用户组数
        /// </param>
        /// <param name="depts">
        /// 可见部门数
        /// </param>
        /// <param name="scopes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConnectorVisibilitySummary(
            global::WorkBuddy.Admin.ConnectorVisibilitySummaryType? type,
            int? members,
            int? groups,
            int? depts,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ConnectorVisibilityScope>? scopes)
        {
            this.Type = type;
            this.Members = members;
            this.Groups = groups;
            this.Depts = depts;
            this.Scopes = scopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorVisibilitySummary" /> class.
        /// </summary>
        public ConnectorVisibilitySummary()
        {
        }

    }
}