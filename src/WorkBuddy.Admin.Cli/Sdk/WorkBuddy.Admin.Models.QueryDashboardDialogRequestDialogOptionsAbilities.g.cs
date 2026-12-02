
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 能力筛选（多选）
    /// </summary>
    public sealed partial class QueryDashboardDialogRequestDialogOptionsAbilities
    {
        /// <summary>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryDashboardDialogRequestDialogOptionsAbilitiesTypeJsonConverter))]
        public global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType? Type { get; set; }

        /// <summary>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<string>? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardDialogRequestDialogOptionsAbilities" /> class.
        /// </summary>
        /// <param name="type">
        /// Example: all
        /// </param>
        /// <param name="data">
        /// Example: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardDialogRequestDialogOptionsAbilities(
            global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilitiesType? type,
            global::System.Collections.Generic.IList<string>? data)
        {
            this.Type = type;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardDialogRequestDialogOptionsAbilities" /> class.
        /// </summary>
        public QueryDashboardDialogRequestDialogOptionsAbilities()
        {
        }

    }
}