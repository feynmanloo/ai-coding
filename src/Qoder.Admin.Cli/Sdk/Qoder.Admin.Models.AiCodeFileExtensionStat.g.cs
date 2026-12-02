
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单个文件扩展名的 AI 代码统计。
    /// </summary>
    public sealed partial class AiCodeFileExtensionStat
    {
        /// <summary>
        /// 文件扩展名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extension")]
        public string? Extension { get; set; }

        /// <summary>
        /// 变更次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeCount")]
        public long? ChangeCount { get; set; }

        /// <summary>
        /// 总新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesAdded")]
        public long? TotalLinesAdded { get; set; }

        /// <summary>
        /// AI 代码占比（百分比）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiShareRate")]
        public double? AiShareRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeFileExtensionStat" /> class.
        /// </summary>
        /// <param name="extension">
        /// 文件扩展名。
        /// </param>
        /// <param name="changeCount">
        /// 变更次数。
        /// </param>
        /// <param name="totalLinesAdded">
        /// 总新增行数。
        /// </param>
        /// <param name="aiShareRate">
        /// AI 代码占比（百分比）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeFileExtensionStat(
            string? extension,
            long? changeCount,
            long? totalLinesAdded,
            double? aiShareRate)
        {
            this.Extension = extension;
            this.ChangeCount = changeCount;
            this.TotalLinesAdded = totalLinesAdded;
            this.AiShareRate = aiShareRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeFileExtensionStat" /> class.
        /// </summary>
        public AiCodeFileExtensionStat()
        {
        }

    }
}