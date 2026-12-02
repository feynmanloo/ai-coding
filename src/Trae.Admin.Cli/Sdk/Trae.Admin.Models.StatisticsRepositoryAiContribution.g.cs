
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个仓库的 AI 代码贡献数据。
    /// </summary>
    public sealed partial class StatisticsRepositoryAiContribution
    {
        /// <summary>
        /// 仓库 URL。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_url")]
        public string? RepoUrl { get; set; }

        /// <summary>
        /// 仓库的 AI 代码贡献数据。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        public global::Trae.Admin.StatisticsRepositoryAiMetrics? Metrics { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsRepositoryAiContribution" /> class.
        /// </summary>
        /// <param name="repoUrl">
        /// 仓库 URL。
        /// </param>
        /// <param name="metrics">
        /// 仓库的 AI 代码贡献数据。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsRepositoryAiContribution(
            string? repoUrl,
            global::Trae.Admin.StatisticsRepositoryAiMetrics? metrics)
        {
            this.RepoUrl = repoUrl;
            this.Metrics = metrics;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsRepositoryAiContribution" /> class.
        /// </summary>
        public StatisticsRepositoryAiContribution()
        {
        }

    }
}