
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// MCP 使用排行条目。
    /// </summary>
    public sealed partial class StatisticsMcpUsage
    {
        /// <summary>
        /// MCP 的名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// MCP 被调用的次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_count")]
        public long? UseCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsMcpUsage" /> class.
        /// </summary>
        /// <param name="name">
        /// MCP 的名称。
        /// </param>
        /// <param name="useCount">
        /// MCP 被调用的次数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsMcpUsage(
            string? name,
            long? useCount)
        {
            this.Name = name;
            this.UseCount = useCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsMcpUsage" /> class.
        /// </summary>
        public StatisticsMcpUsage()
        {
        }

    }
}