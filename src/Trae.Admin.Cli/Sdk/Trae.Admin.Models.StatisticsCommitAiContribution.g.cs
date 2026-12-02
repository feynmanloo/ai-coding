
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个提交记录的 AI 代码贡献数据。
    /// </summary>
    public sealed partial class StatisticsCommitAiContribution
    {
        /// <summary>
        /// 提交哈希。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commit_id")]
        public string? CommitId { get; set; }

        /// <summary>
        /// 仓库 URL。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_url")]
        public string? RepoUrl { get; set; }

        /// <summary>
        /// 提交者邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// 提交时间，Unix 毫秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commit_time")]
        public long? CommitTime { get; set; }

        /// <summary>
        /// 该提交中由 TRAE AI 生成的代码行数，包括代码补全、内置智能体 Chat 和 Agent 以及自定义智能体生成的代码行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_commit_lines")]
        public long? AiCommitLines { get; set; }

        /// <summary>
        /// 该提交中非 TRAE AI 生成的代码行数，包括人工编写的代码行，以及未识别到是人工还是其他 AI 工具生成的代码行。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("non_ai_commit_lines")]
        public long? NonAiCommitLines { get; set; }

        /// <summary>
        /// 该提交包含的代码总行数，即 `ai_commit_lines` 与 `non_ai_commit_lines` 之和。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_commit_lines")]
        public long? TotalCommitLines { get; set; }

        /// <summary>
        /// 该提交的 AI 代码贡献率（%）。计算公式：`ai_commit_lines` ÷ `total_commit_lines` × 100%。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_contribution_rate")]
        public double? AiContributionRate { get; set; }

        /// <summary>
        /// 该提交是否命中「异常 Commit 排除规则」：`true` 命中；`false` 未命中。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("abnormal_commit")]
        public bool? AbnormalCommit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsCommitAiContribution" /> class.
        /// </summary>
        /// <param name="commitId">
        /// 提交哈希。
        /// </param>
        /// <param name="repoUrl">
        /// 仓库 URL。
        /// </param>
        /// <param name="email">
        /// 提交者邮箱。
        /// </param>
        /// <param name="userId">
        /// 成员的 ID。
        /// </param>
        /// <param name="commitTime">
        /// 提交时间，Unix 毫秒时间戳。
        /// </param>
        /// <param name="aiCommitLines">
        /// 该提交中由 TRAE AI 生成的代码行数，包括代码补全、内置智能体 Chat 和 Agent 以及自定义智能体生成的代码行数。
        /// </param>
        /// <param name="nonAiCommitLines">
        /// 该提交中非 TRAE AI 生成的代码行数，包括人工编写的代码行，以及未识别到是人工还是其他 AI 工具生成的代码行。
        /// </param>
        /// <param name="totalCommitLines">
        /// 该提交包含的代码总行数，即 `ai_commit_lines` 与 `non_ai_commit_lines` 之和。
        /// </param>
        /// <param name="aiContributionRate">
        /// 该提交的 AI 代码贡献率（%）。计算公式：`ai_commit_lines` ÷ `total_commit_lines` × 100%。
        /// </param>
        /// <param name="abnormalCommit">
        /// 该提交是否命中「异常 Commit 排除规则」：`true` 命中；`false` 未命中。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsCommitAiContribution(
            string? commitId,
            string? repoUrl,
            string? email,
            long? userId,
            long? commitTime,
            long? aiCommitLines,
            long? nonAiCommitLines,
            long? totalCommitLines,
            double? aiContributionRate,
            bool? abnormalCommit)
        {
            this.CommitId = commitId;
            this.RepoUrl = repoUrl;
            this.Email = email;
            this.UserId = userId;
            this.CommitTime = commitTime;
            this.AiCommitLines = aiCommitLines;
            this.NonAiCommitLines = nonAiCommitLines;
            this.TotalCommitLines = totalCommitLines;
            this.AiContributionRate = aiContributionRate;
            this.AbnormalCommit = abnormalCommit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsCommitAiContribution" /> class.
        /// </summary>
        public StatisticsCommitAiContribution()
        {
        }

    }
}