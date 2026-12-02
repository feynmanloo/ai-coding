
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AiCodeCommitDetailList
    {
        /// <summary>
        /// 提交详情列表（保持请求顺序）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commits")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeCommitDetail>? Commits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeCommitDetailList" /> class.
        /// </summary>
        /// <param name="commits">
        /// 提交详情列表（保持请求顺序）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeCommitDetailList(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeCommitDetail>? commits)
        {
            this.Commits = commits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeCommitDetailList" /> class.
        /// </summary>
        public AiCodeCommitDetailList()
        {
        }

    }
}