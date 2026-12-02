
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 仅当上传了 package 时返回
    /// </summary>
    public sealed partial class UploadSkillResponseDataZip
    {
        /// <summary>
        /// Example: 10240
        /// </summary>
        /// <example>10240</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeBytes")]
        public long? SizeBytes { get; set; }

        /// <summary>
        /// Example: d41d8cd98f00b204e9800998ecf8427e
        /// </summary>
        /// <example>d41d8cd98f00b204e9800998ecf8427e</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("md5")]
        public string? Md5 { get; set; }

        /// <summary>
        /// Example: e3b0c44298fc1c149afbf4c8996fb924...
        /// </summary>
        /// <example>e3b0c44298fc1c149afbf4c8996fb924...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadSkillResponseDataZip" /> class.
        /// </summary>
        /// <param name="sizeBytes">
        /// Example: 10240
        /// </param>
        /// <param name="md5">
        /// Example: d41d8cd98f00b204e9800998ecf8427e
        /// </param>
        /// <param name="sha256">
        /// Example: e3b0c44298fc1c149afbf4c8996fb924...
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadSkillResponseDataZip(
            long? sizeBytes,
            string? md5,
            string? sha256)
        {
            this.SizeBytes = sizeBytes;
            this.Md5 = md5;
            this.Sha256 = sha256;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadSkillResponseDataZip" /> class.
        /// </summary>
        public UploadSkillResponseDataZip()
        {
        }

    }
}