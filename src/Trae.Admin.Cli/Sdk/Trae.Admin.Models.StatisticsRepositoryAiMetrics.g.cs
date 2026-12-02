
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 仓库的 AI 代码贡献数据。
    /// </summary>
    public sealed partial class StatisticsRepositoryAiMetrics
    {
        /// <summary>
        /// AI 代码贡献率（%）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_contribution_rate")]
        public double? AiContributionRate { get; set; }

        /// <summary>
        /// AI 生成的代码被提交到仓库的总行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_commit_lines")]
        public long? AiCommitLines { get; set; }

        /// <summary>
        /// 非 AI 生成的代码被提交到仓库的总行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("non_ai_commit_lines")]
        public long? NonAiCommitLines { get; set; }

        /// <summary>
        /// 提交到仓库的总代码行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_commit_lines")]
        public long? TotalCommitLines { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsRepositoryAiMetrics" /> class.
        /// </summary>
        /// <param name="aiContributionRate">
        /// AI 代码贡献率（%）。
        /// </param>
        /// <param name="aiCommitLines">
        /// AI 生成的代码被提交到仓库的总行数。
        /// </param>
        /// <param name="nonAiCommitLines">
        /// 非 AI 生成的代码被提交到仓库的总行数。
        /// </param>
        /// <param name="totalCommitLines">
        /// 提交到仓库的总代码行数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsRepositoryAiMetrics(
            double? aiContributionRate,
            long? aiCommitLines,
            long? nonAiCommitLines,
            long? totalCommitLines)
        {
            this.AiContributionRate = aiContributionRate;
            this.AiCommitLines = aiCommitLines;
            this.NonAiCommitLines = nonAiCommitLines;
            this.TotalCommitLines = totalCommitLines;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsRepositoryAiMetrics" /> class.
        /// </summary>
        public StatisticsRepositoryAiMetrics()
        {
        }

    }
}