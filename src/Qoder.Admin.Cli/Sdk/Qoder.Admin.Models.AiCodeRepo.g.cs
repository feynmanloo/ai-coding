
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 有 AI 代码活动的仓库。
    /// </summary>
    public sealed partial class AiCodeRepo
    {
        /// <summary>
        /// 仓库名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoName")]
        public string? RepoName { get; set; }

        /// <summary>
        /// 提交次数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitCount")]
        public long? CommitCount { get; set; }

        /// <summary>
        /// 总新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesAdded")]
        public long? TotalLinesAdded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRepo" /> class.
        /// </summary>
        /// <param name="repoName">
        /// 仓库名称。
        /// </param>
        /// <param name="commitCount">
        /// 提交次数。
        /// </param>
        /// <param name="totalLinesAdded">
        /// 总新增行数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeRepo(
            string? repoName,
            long? commitCount,
            long? totalLinesAdded)
        {
            this.RepoName = repoName;
            this.CommitCount = commitCount;
            this.TotalLinesAdded = totalLinesAdded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRepo" /> class.
        /// </summary>
        public AiCodeRepo()
        {
        }

    }
}