
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单个提交的 AI 代码归因详情。
    /// </summary>
    public sealed partial class AiCodeCommitDetail
    {
        /// <summary>
        /// 提交哈希。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitHash")]
        public string? CommitHash { get; set; }

        /// <summary>
        /// Commit 的产生方式：`amend`、`squash`、`fixup`、`pick`、`normal`、`cherry-pick` 或 `""`（空字符串）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rebaseType")]
        public string? RebaseType { get; set; }

        /// <summary>
        /// 被本次提交替换的原始 commit hash 列表；原始 commit 不可追溯时不返回该字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("originalCommitIds")]
        public global::System.Collections.Generic.IList<string>? OriginalCommitIds { get; set; }

        /// <summary>
        /// 文件级 AI 归因注解。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rangeAnnotations")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotation>? RangeAnnotations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeCommitDetail" /> class.
        /// </summary>
        /// <param name="commitHash">
        /// 提交哈希。
        /// </param>
        /// <param name="rebaseType">
        /// Commit 的产生方式：`amend`、`squash`、`fixup`、`pick`、`normal`、`cherry-pick` 或 `""`（空字符串）。
        /// </param>
        /// <param name="originalCommitIds">
        /// 被本次提交替换的原始 commit hash 列表；原始 commit 不可追溯时不返回该字段。
        /// </param>
        /// <param name="rangeAnnotations">
        /// 文件级 AI 归因注解。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeCommitDetail(
            string? commitHash,
            string? rebaseType,
            global::System.Collections.Generic.IList<string>? originalCommitIds,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotation>? rangeAnnotations)
        {
            this.CommitHash = commitHash;
            this.RebaseType = rebaseType;
            this.OriginalCommitIds = originalCommitIds;
            this.RangeAnnotations = rangeAnnotations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeCommitDetail" /> class.
        /// </summary>
        public AiCodeCommitDetail()
        {
        }

    }
}