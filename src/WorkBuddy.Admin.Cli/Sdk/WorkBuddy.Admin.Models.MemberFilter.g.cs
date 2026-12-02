
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 成员筛选
    /// </summary>
    public sealed partial class MemberFilter
    {
        /// <summary>
        /// 筛选类型<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.MemberFilterTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.MemberFilterType Type { get; set; }

        /// <summary>
        /// 当type为selected时的成员ID列表<br/>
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
        /// Initializes a new instance of the <see cref="MemberFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// 筛选类型<br/>
        /// Example: all
        /// </param>
        /// <param name="data">
        /// 当type为selected时的成员ID列表<br/>
        /// Example: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberFilter(
            global::WorkBuddy.Admin.MemberFilterType type,
            global::System.Collections.Generic.IList<string>? data)
        {
            this.Type = type;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberFilter" /> class.
        /// </summary>
        public MemberFilter()
        {
        }

    }
}