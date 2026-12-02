
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseMcpRankingData
    {
        /// <summary>
        /// MCP 使用排行列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_list")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? McpList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMcpRankingData" /> class.
        /// </summary>
        /// <param name="mcpList">
        /// MCP 使用排行列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseMcpRankingData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? mcpList)
        {
            this.McpList = mcpList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMcpRankingData" /> class.
        /// </summary>
        public GetEnterpriseMcpRankingData()
        {
        }

    }
}