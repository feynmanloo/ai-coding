
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单日 AI 代码占比数据。
    /// </summary>
    public sealed partial class AiCodeDailyTrendItem
    {
        /// <summary>
        /// 日期（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("date")]
        public global::System.DateTime? Date { get; set; }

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
        /// 已提交代码中非 AI 编辑行数（新增 + 删除，按行截断不低于 0）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("otherLinesChanged")]
        public long? OtherLinesChanged { get; set; }

        /// <summary>
        /// Deprecated，计划在 2027 年 1 月 31 日后移除；值与 `aiLinesChanged` 相同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiLinesAdded")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? AiLinesAdded { get; set; }

        /// <summary>
        /// 非 AI 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("otherLinesAdded")]
        public long? OtherLinesAdded { get; set; }

        /// <summary>
        /// AI 代码占比，`aiLinesChanged / totalLinesChanged`（百分比）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiShareRate")]
        public double? AiShareRate { get; set; }

        /// <summary>
        /// 提交次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitCount")]
        public long? CommitCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendItem" /> class.
        /// </summary>
        /// <param name="date">
        /// 日期（ISO 8601）。
        /// </param>
        /// <param name="totalLinesChanged">
        /// 已提交代码总编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="aiLinesChanged">
        /// 已提交代码中 AI 编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="otherLinesChanged">
        /// 已提交代码中非 AI 编辑行数（新增 + 删除，按行截断不低于 0）。
        /// </param>
        /// <param name="otherLinesAdded">
        /// 非 AI 新增行数。
        /// </param>
        /// <param name="aiShareRate">
        /// AI 代码占比，`aiLinesChanged / totalLinesChanged`（百分比）。
        /// </param>
        /// <param name="commitCount">
        /// 提交次数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeDailyTrendItem(
            global::System.DateTime? date,
            long? totalLinesChanged,
            long? aiLinesChanged,
            long? otherLinesChanged,
            long? otherLinesAdded,
            double? aiShareRate,
            long? commitCount)
        {
            this.Date = date;
            this.TotalLinesChanged = totalLinesChanged;
            this.AiLinesChanged = aiLinesChanged;
            this.OtherLinesChanged = otherLinesChanged;
            this.OtherLinesAdded = otherLinesAdded;
            this.AiShareRate = aiShareRate;
            this.CommitCount = commitCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendItem" /> class.
        /// </summary>
        public AiCodeDailyTrendItem()
        {
        }

    }
}