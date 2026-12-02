
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAiCodeTrackingCommitDetailsRequest
    {
        /// <summary>
        /// 提交哈希列表，最多 50 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitHashes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> CommitHashes { get; set; }

        /// <summary>
        /// 分支名称（用于限定查询范围）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch")]
        public string? Branch { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeTrackingCommitDetailsRequest" /> class.
        /// </summary>
        /// <param name="commitHashes">
        /// 提交哈希列表，最多 50 个。
        /// </param>
        /// <param name="branch">
        /// 分支名称（用于限定查询范围）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAiCodeTrackingCommitDetailsRequest(
            global::System.Collections.Generic.IList<string> commitHashes,
            string? branch)
        {
            this.CommitHashes = commitHashes ?? throw new global::System.ArgumentNullException(nameof(commitHashes));
            this.Branch = branch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeTrackingCommitDetailsRequest" /> class.
        /// </summary>
        public GetAiCodeTrackingCommitDetailsRequest()
        {
        }

    }
}