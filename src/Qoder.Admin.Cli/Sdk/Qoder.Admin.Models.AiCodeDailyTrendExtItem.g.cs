
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单日按文件扩展名（语言）的 Agent 代码数据。
    /// </summary>
    public sealed partial class AiCodeDailyTrendExtItem
    {
        /// <summary>
        /// 日期（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("date")]
        public global::System.DateTime? Date { get; set; }

        /// <summary>
        /// 文件扩展名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileExtension")]
        public string? FileExtension { get; set; }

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
        /// 总新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesAdded")]
        public long? TotalLinesAdded { get; set; }

        /// <summary>
        /// Deprecated，计划在 2027 年 1 月 31 日后移除；值与 `aiLinesChanged` 相同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiLinesAdded")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? AiLinesAdded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendExtItem" /> class.
        /// </summary>
        /// <param name="date">
        /// 日期（ISO 8601）。
        /// </param>
        /// <param name="fileExtension">
        /// 文件扩展名。
        /// </param>
        /// <param name="totalLinesChanged">
        /// 已提交代码总编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="aiLinesChanged">
        /// 已提交代码中 AI 编辑行数（新增 + 删除）。
        /// </param>
        /// <param name="totalLinesAdded">
        /// 总新增行数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeDailyTrendExtItem(
            global::System.DateTime? date,
            string? fileExtension,
            long? totalLinesChanged,
            long? aiLinesChanged,
            long? totalLinesAdded)
        {
            this.Date = date;
            this.FileExtension = fileExtension;
            this.TotalLinesChanged = totalLinesChanged;
            this.AiLinesChanged = aiLinesChanged;
            this.TotalLinesAdded = totalLinesAdded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeDailyTrendExtItem" /> class.
        /// </summary>
        public AiCodeDailyTrendExtItem()
        {
        }

    }
}