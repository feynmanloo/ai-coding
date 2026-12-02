
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个成员的 MCP 使用排行。
    /// </summary>
    public sealed partial class StatisticsUserMcpRanking
    {
        /// <summary>
        /// 成员的 ID（该接口以字符串返回）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 该成员的 MCP 使用排行数据。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_list")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? McpList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsUserMcpRanking" /> class.
        /// </summary>
        /// <param name="userId">
        /// 成员的 ID（该接口以字符串返回）。
        /// </param>
        /// <param name="email">
        /// 成员的邮箱。
        /// </param>
        /// <param name="accountType">
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。
        /// </param>
        /// <param name="mcpList">
        /// 该成员的 MCP 使用排行数据。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsUserMcpRanking(
            string? userId,
            string? email,
            int? accountType,
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsMcpUsage>? mcpList)
        {
            this.UserId = userId;
            this.Email = email;
            this.AccountType = accountType;
            this.McpList = mcpList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsUserMcpRanking" /> class.
        /// </summary>
        public StatisticsUserMcpRanking()
        {
        }

    }
}