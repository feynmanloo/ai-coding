
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员 AI 代码贡献统计。
    /// </summary>
    public sealed partial class AiCodeMemberRankingItem
    {
        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员邮箱（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员显示名（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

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
        /// Initializes a new instance of the <see cref="AiCodeMemberRankingItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="email">
        /// 成员邮箱（可能为空）。
        /// </param>
        /// <param name="displayName">
        /// 成员显示名（可能为空）。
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
        /// <param name="aiShareRate">
        /// AI 代码占比，`aiLinesChanged / totalLinesChanged`（百分比）。
        /// </param>
        /// <param name="commitCount">
        /// 提交次数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeMemberRankingItem(
            string? userId,
            string? email,
            string? displayName,
            long? totalLinesChanged,
            long? aiLinesChanged,
            long? totalLinesAdded,
            double? aiShareRate,
            long? commitCount)
        {
            this.UserId = userId;
            this.Email = email;
            this.DisplayName = displayName;
            this.TotalLinesChanged = totalLinesChanged;
            this.AiLinesChanged = aiLinesChanged;
            this.TotalLinesAdded = totalLinesAdded;
            this.AiShareRate = aiShareRate;
            this.CommitCount = commitCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeMemberRankingItem" /> class.
        /// </summary>
        public AiCodeMemberRankingItem()
        {
        }

    }
}