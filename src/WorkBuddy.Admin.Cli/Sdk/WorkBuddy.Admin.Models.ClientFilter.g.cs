
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 客户端筛选
    /// </summary>
    public sealed partial class ClientFilter
    {
        /// <summary>
        /// 筛选类型<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.ClientFilterTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ClientFilterType Type { get; set; }

        /// <summary>
        /// 当type为selected时的客户端选择列表<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ClientFilterDataItem>? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// 筛选类型<br/>
        /// Example: all
        /// </param>
        /// <param name="data">
        /// 当type为selected时的客户端选择列表<br/>
        /// Example: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClientFilter(
            global::WorkBuddy.Admin.ClientFilterType type,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ClientFilterDataItem>? data)
        {
            this.Type = type;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientFilter" /> class.
        /// </summary>
        public ClientFilter()
        {
        }

    }
}