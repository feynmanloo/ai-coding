
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateExtensionInCollectionMultipartRequest
    {
        /// <summary>
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] File { get; set; }

        /// <summary>
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// JSON-encoded CreateExtensionInCollectionMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionInCollectionMultipartRequest" /> class.
        /// </summary>
        /// <param name="file">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="filename">
        /// 一个 Plugin 或 Skill ZIP，最大 50 MiB。
        /// </param>
        /// <param name="metadata">
        /// JSON-encoded CreateExtensionInCollectionMetadata（part Content-Type 必须为 application/json；无参数时传 {}）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateExtensionInCollectionMultipartRequest(
            byte[] file,
            string filename,
            string metadata)
        {
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionInCollectionMultipartRequest" /> class.
        /// </summary>
        public CreateExtensionInCollectionMultipartRequest()
        {
        }

    }
}