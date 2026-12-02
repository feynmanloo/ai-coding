
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUserMcpRankingData
    {
        /// <summary>
        /// 按成员组织的 MCP 使用排行列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_mcp_list")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserMcpRanking>? UserMcpList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserMcpRankingData" /> class.
        /// </summary>
        /// <param name="userMcpList">
        /// 按成员组织的 MCP 使用排行列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUserMcpRankingData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserMcpRanking>? userMcpList)
        {
            this.UserMcpList = userMcpList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserMcpRankingData" /> class.
        /// </summary>
        public GetUserMcpRankingData()
        {
        }

    }
}