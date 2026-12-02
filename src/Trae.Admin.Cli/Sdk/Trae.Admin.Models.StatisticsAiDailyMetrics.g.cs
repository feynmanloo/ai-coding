
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单日的 AI 使用指标，字段同 `StatisticsAiMetrics`，另含 `date`。
    /// </summary>
    public sealed partial class StatisticsAiDailyMetrics
    {
        /// <summary>
        /// 日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </summary>
        /// <example>2026-08-01</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("date")]
        public string? Date { get; set; }

        /// <summary>
        /// AI 生成代码在总代码产出中的占比（%）。计算公式：（`ai_generated_code_lines` ÷ 期间内生成的总代码行数）× 100%。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_generation_rate")]
        public double? AiGenerationRate { get; set; }

        /// <summary>
        /// AI 代码贡献率，即最终提交到仓库的代码中 AI 生成代码的占比（%）。计算公式：（`ai_commit_lines` ÷ `total_commit_lines`）× 100%。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_contribution_rate")]
        public double? AiContributionRate { get; set; }

        /// <summary>
        /// 在问答和自动补全功能中，AI 生成的代码总行数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_generated_code_lines")]
        public long? AiGeneratedCodeLines { get; set; }

        /// <summary>
        /// 在问答功能中，AI 生成的总代码行数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_code_gen_lines")]
        public long? ChatCodeGenLines { get; set; }

        /// <summary>
        /// 在问答功能中，AI 生成的代码被采纳的总行数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_code_accept_lines")]
        public long? ChatCodeAcceptLines { get; set; }

        /// <summary>
        /// CUE 提供代码建议的总次数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cue_recommend_count")]
        public long? CueRecommendCount { get; set; }

        /// <summary>
        /// CUE 提供的代码建议被采纳的总次数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cue_recommend_accepted")]
        public long? CueRecommendAccepted { get; set; }

        /// <summary>
        /// CUE 提供的代码建议所包含的总代码行数（CUE 推荐代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cue_code_gen_lines")]
        public long? CueCodeGenLines { get; set; }

        /// <summary>
        /// CUE 提供且被采纳的代码建议所包含的总代码行数（CUE 采纳代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cue_code_accept_lines")]
        public long? CueCodeAcceptLines { get; set; }

        /// <summary>
        /// AI 生成的代码被提交到仓库的总行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_commit_lines")]
        public long? AiCommitLines { get; set; }

        /// <summary>
        /// 非 AI 生成的代码被提交到仓库的总行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("non_ai_commit_lines")]
        public long? NonAiCommitLines { get; set; }

        /// <summary>
        /// 提交到仓库的总代码行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_commit_lines")]
        public long? TotalCommitLines { get; set; }

        /// <summary>
        /// TRAE、TRAE Plugin 中 Agent 和 CUE 推荐的代码行数，加上 TRAE CLI 采纳的代码行数。计算公式：`agent_code_gen_lines` + `cue_code_gen_lines` + `cli_code_accept_lines`。数据来源：TRAE、TRAE Plugin、TRAE CLI（0.218.0 及以上版本）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_code_gen_lines")]
        public long? TotalCodeGenLines { get; set; }

        /// <summary>
        /// TRAE、TRAE Plugin 中 Agent 和 CUE 推荐且被采纳的代码行数，加上 TRAE CLI 采纳的代码行数。计算公式：`agent_code_accept_lines` + `cue_code_accept_lines` + `cli_code_accept_lines`。数据来源：TRAE、TRAE Plugin、TRAE CLI（0.218.0 及以上版本）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_code_accept_lines")]
        public long? TotalCodeAcceptLines { get; set; }

        /// <summary>
        /// 在 Agent 问答功能中，AI 提供的代码建议所包含的总代码行数（Agent 推荐代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_code_gen_lines")]
        public long? AgentCodeGenLines { get; set; }

        /// <summary>
        /// 在 Agent 问答功能中，AI 提供且被采纳的代码建议所包含的总代码行数（Agent 采纳代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_code_accept_lines")]
        public long? AgentCodeAcceptLines { get; set; }

        /// <summary>
        /// 总问答次数。数据来源：TRAE、TRAE Plugin、TRAE CLI、TraeWork 桌面版与网页版、TRAE 移动端。注意：企业接口（`GET /openapi/v1/statistics/core-metrics`）仅在 `daily_trend` 中返回该字段，汇总 `metrics` 中不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_requests")]
        public long? TotalRequests { get; set; }

        /// <summary>
        /// 与内置智能体 “Chat” 产生的问答次数。数据来源：TRAE、TRAE Plugin。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_requests")]
        public long? ChatRequests { get; set; }

        /// <summary>
        /// 与 Agent 产生的问答次数，包含：在 TRAE 中与内置智能体 “Agent”、“SOLO Agent” 以及自定义智能体产生的问答次数；在 TRAE Plugin 中与内置智能体 “Agent” 与自定义智能体产生的问答次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_requests")]
        public long? AgentRequests { get; set; }

        /// <summary>
        /// Agent 输出被采纳的次数，包含：在 TRAE 中内置智能体 “Agent”、“SOLO Agent” 以及自定义智能体的输出被采纳的次数；在 TRAE Plugin 中内置智能体 “Agent” 与自定义智能体的输出被采纳的次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_accepted_requests")]
        public long? AgentAcceptedRequests { get; set; }

        /// <summary>
        /// 在 TRAE CLI 中产生的问答次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cli_requests")]
        public long? CliRequests { get; set; }

        /// <summary>
        /// 在 TRAE CLI 中，AI 生成的代码被采纳的总行数。CLI 中推荐即采纳，因此该值也等于 CLI 推荐的代码行数。数据来源：TRAE CLI（0.218.0 及以上版本）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cli_code_accept_lines")]
        public long? CliCodeAcceptLines { get; set; }

        /// <summary>
        /// 在 TraeWork 桌面版与网页版，以及 TRAE 移动端中产生的问答次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("work_requests")]
        public long? WorkRequests { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsAiDailyMetrics" /> class.
        /// </summary>
        /// <param name="date">
        /// 日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="aiGenerationRate">
        /// AI 生成代码在总代码产出中的占比（%）。计算公式：（`ai_generated_code_lines` ÷ 期间内生成的总代码行数）× 100%。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="aiContributionRate">
        /// AI 代码贡献率，即最终提交到仓库的代码中 AI 生成代码的占比（%）。计算公式：（`ai_commit_lines` ÷ `total_commit_lines`）× 100%。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="aiGeneratedCodeLines">
        /// 在问答和自动补全功能中，AI 生成的代码总行数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="chatCodeGenLines">
        /// 在问答功能中，AI 生成的总代码行数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="chatCodeAcceptLines">
        /// 在问答功能中，AI 生成的代码被采纳的总行数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="cueRecommendCount">
        /// CUE 提供代码建议的总次数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="cueRecommendAccepted">
        /// CUE 提供的代码建议被采纳的总次数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="cueCodeGenLines">
        /// CUE 提供的代码建议所包含的总代码行数（CUE 推荐代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="cueCodeAcceptLines">
        /// CUE 提供且被采纳的代码建议所包含的总代码行数（CUE 采纳代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="aiCommitLines">
        /// AI 生成的代码被提交到仓库的总行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </param>
        /// <param name="nonAiCommitLines">
        /// 非 AI 生成的代码被提交到仓库的总行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </param>
        /// <param name="totalCommitLines">
        /// 提交到仓库的总代码行数。数据来源：TRAE、TRAE Plugin。查询范围内仅含原有口径上报数据时按原有口径计算；同时包含原有口径与 Git AI 口径数据时，聚合整个查询范围的数据后再计算。
        /// </param>
        /// <param name="totalCodeGenLines">
        /// TRAE、TRAE Plugin 中 Agent 和 CUE 推荐的代码行数，加上 TRAE CLI 采纳的代码行数。计算公式：`agent_code_gen_lines` + `cue_code_gen_lines` + `cli_code_accept_lines`。数据来源：TRAE、TRAE Plugin、TRAE CLI（0.218.0 及以上版本）。
        /// </param>
        /// <param name="totalCodeAcceptLines">
        /// TRAE、TRAE Plugin 中 Agent 和 CUE 推荐且被采纳的代码行数，加上 TRAE CLI 采纳的代码行数。计算公式：`agent_code_accept_lines` + `cue_code_accept_lines` + `cli_code_accept_lines`。数据来源：TRAE、TRAE Plugin、TRAE CLI（0.218.0 及以上版本）。
        /// </param>
        /// <param name="agentCodeGenLines">
        /// 在 Agent 问答功能中，AI 提供的代码建议所包含的总代码行数（Agent 推荐代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="agentCodeAcceptLines">
        /// 在 Agent 问答功能中，AI 提供且被采纳的代码建议所包含的总代码行数（Agent 采纳代码行数）。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="totalRequests">
        /// 总问答次数。数据来源：TRAE、TRAE Plugin、TRAE CLI、TraeWork 桌面版与网页版、TRAE 移动端。注意：企业接口（`GET /openapi/v1/statistics/core-metrics`）仅在 `daily_trend` 中返回该字段，汇总 `metrics` 中不返回。
        /// </param>
        /// <param name="chatRequests">
        /// 与内置智能体 “Chat” 产生的问答次数。数据来源：TRAE、TRAE Plugin。
        /// </param>
        /// <param name="agentRequests">
        /// 与 Agent 产生的问答次数，包含：在 TRAE 中与内置智能体 “Agent”、“SOLO Agent” 以及自定义智能体产生的问答次数；在 TRAE Plugin 中与内置智能体 “Agent” 与自定义智能体产生的问答次数。
        /// </param>
        /// <param name="agentAcceptedRequests">
        /// Agent 输出被采纳的次数，包含：在 TRAE 中内置智能体 “Agent”、“SOLO Agent” 以及自定义智能体的输出被采纳的次数；在 TRAE Plugin 中内置智能体 “Agent” 与自定义智能体的输出被采纳的次数。
        /// </param>
        /// <param name="cliRequests">
        /// 在 TRAE CLI 中产生的问答次数。
        /// </param>
        /// <param name="cliCodeAcceptLines">
        /// 在 TRAE CLI 中，AI 生成的代码被采纳的总行数。CLI 中推荐即采纳，因此该值也等于 CLI 推荐的代码行数。数据来源：TRAE CLI（0.218.0 及以上版本）。
        /// </param>
        /// <param name="workRequests">
        /// 在 TraeWork 桌面版与网页版，以及 TRAE 移动端中产生的问答次数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsAiDailyMetrics(
            string? date,
            double? aiGenerationRate,
            double? aiContributionRate,
            long? aiGeneratedCodeLines,
            long? chatCodeGenLines,
            long? chatCodeAcceptLines,
            long? cueRecommendCount,
            long? cueRecommendAccepted,
            long? cueCodeGenLines,
            long? cueCodeAcceptLines,
            long? aiCommitLines,
            long? nonAiCommitLines,
            long? totalCommitLines,
            long? totalCodeGenLines,
            long? totalCodeAcceptLines,
            long? agentCodeGenLines,
            long? agentCodeAcceptLines,
            long? totalRequests,
            long? chatRequests,
            long? agentRequests,
            long? agentAcceptedRequests,
            long? cliRequests,
            long? cliCodeAcceptLines,
            long? workRequests)
        {
            this.Date = date;
            this.AiGenerationRate = aiGenerationRate;
            this.AiContributionRate = aiContributionRate;
            this.AiGeneratedCodeLines = aiGeneratedCodeLines;
            this.ChatCodeGenLines = chatCodeGenLines;
            this.ChatCodeAcceptLines = chatCodeAcceptLines;
            this.CueRecommendCount = cueRecommendCount;
            this.CueRecommendAccepted = cueRecommendAccepted;
            this.CueCodeGenLines = cueCodeGenLines;
            this.CueCodeAcceptLines = cueCodeAcceptLines;
            this.AiCommitLines = aiCommitLines;
            this.NonAiCommitLines = nonAiCommitLines;
            this.TotalCommitLines = totalCommitLines;
            this.TotalCodeGenLines = totalCodeGenLines;
            this.TotalCodeAcceptLines = totalCodeAcceptLines;
            this.AgentCodeGenLines = agentCodeGenLines;
            this.AgentCodeAcceptLines = agentCodeAcceptLines;
            this.TotalRequests = totalRequests;
            this.ChatRequests = chatRequests;
            this.AgentRequests = agentRequests;
            this.AgentAcceptedRequests = agentAcceptedRequests;
            this.CliRequests = cliRequests;
            this.CliCodeAcceptLines = cliCodeAcceptLines;
            this.WorkRequests = workRequests;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsAiDailyMetrics" /> class.
        /// </summary>
        public StatisticsAiDailyMetrics()
        {
        }

    }
}