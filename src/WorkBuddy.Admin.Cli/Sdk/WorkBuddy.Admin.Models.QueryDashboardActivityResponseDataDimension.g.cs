
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 维度信息
    /// </summary>
    public sealed partial class QueryDashboardActivityResponseDataDimension
    {
        /// <summary>
        /// 维度类型<br/>
        /// Example: clientName
        /// </summary>
        /// <example>clientName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// 维度显示名称<br/>
        /// Example: 客户端名称
        /// </summary>
        /// <example>客户端名称</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataDimension" /> class.
        /// </summary>
        /// <param name="type">
        /// 维度类型<br/>
        /// Example: clientName
        /// </param>
        /// <param name="label">
        /// 维度显示名称<br/>
        /// Example: 客户端名称
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityResponseDataDimension(
            string? type,
            string? label)
        {
            this.Type = type;
            this.Label = label;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityResponseDataDimension" /> class.
        /// </summary>
        public QueryDashboardActivityResponseDataDimension()
        {
        }

    }
}