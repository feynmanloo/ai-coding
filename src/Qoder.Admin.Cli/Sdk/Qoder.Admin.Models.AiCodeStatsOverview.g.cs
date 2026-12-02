
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// AI 代码统计概览。
    /// </summary>
    public sealed partial class AiCodeStatsOverview
    {
        /// <summary>
        /// 已提交代码总编辑行数（新增 + 删除）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesChanged")]
        public long? TotalLinesChanged { get; set; }

        /// <summary>
        /// 已提交代码中 AI 编辑行数（新增 + 删除）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiLinesChanged")]
        public long? AiLinesChanged { get; set; }

        /// <summary>
        /// 已接受的 AI 编辑行数（新增 + 删除）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("acceptedLinesChanged")]
        public long? AcceptedLinesChanged { get; set; }

        /// <summary>
        /// Deprecated，计划在 2027 年 1 月 31 日后移除；值与 `totalLinesChanged` 相同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("committedTotalLinesEdit")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? CommittedTotalLinesEdit { get; set; }

        /// <summary>
        /// Deprecated，计划在 2027 年 1 月 31 日后移除；值与 `aiLinesChanged` 相同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("committedAiLinesEdit")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? CommittedAiLinesEdit { get; set; }

        /// <summary>
        /// Deprecated，计划在 2027 年 1 月 31 日后移除；值与 `acceptedLinesChanged` 相同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("acceptedLinesEdit")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? AcceptedLinesEdit { get; set; }

        /// <summary>
        /// AI 代码占比，`aiLinesChanged / totalLinesChanged`（百分比）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiShareRate")]
        public double? AiShareRate { get; set; }

        /// <summary>
        /// Agent 编辑次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentEditCount")]
        public long? AgentEditCount { get; set; }

        /// <summary>
        /// Tab 补全次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tabCompletionCount")]
        public long? TabCompletionCount { get; set; }

        /// <summary>
        /// 对话消息数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messageCount")]
        public long? MessageCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeStatsOverview" /> class.
        /// </summary>
        /// <param name="totalLinesChanged">
        /// 已提交代码总编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="aiLinesChanged">
        /// 已提交代码中 AI 编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="acceptedLinesChanged">
        /// 已接受的 AI 编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="aiShareRate">
        /// AI 代码占比，`aiLinesChanged / totalLinesChanged`（百分比）。
        /// </param>
        /// <param name="agentEditCount">
        /// Agent 编辑次数。
        /// </param>
        /// <param name="tabCompletionCount">
        /// Tab 补全次数。
        /// </param>
        /// <param name="messageCount">
        /// 对话消息数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeStatsOverview(
            long? totalLinesChanged,
            long? aiLinesChanged,
            long? acceptedLinesChanged,
            double? aiShareRate,
            long? agentEditCount,
            long? tabCompletionCount,
            long? messageCount)
        {
            this.TotalLinesChanged = totalLinesChanged;
            this.AiLinesChanged = aiLinesChanged;
            this.AcceptedLinesChanged = acceptedLinesChanged;
            this.AiShareRate = aiShareRate;
            this.AgentEditCount = agentEditCount;
            this.TabCompletionCount = tabCompletionCount;
            this.MessageCount = messageCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeStatsOverview" /> class.
        /// </summary>
        public AiCodeStatsOverview()
        {
        }

    }
}