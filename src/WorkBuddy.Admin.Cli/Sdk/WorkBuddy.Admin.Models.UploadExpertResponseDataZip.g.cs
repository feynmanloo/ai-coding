
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 仅当上传了 package 时返回
    /// </summary>
    public sealed partial class UploadExpertResponseDataZip
    {
        /// <summary>
        /// Example: 10240
        /// </summary>
        /// <example>10240</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeBytes")]
        public long? SizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("md5")]
        public string? Md5 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertResponseDataZip" /> class.
        /// </summary>
        /// <param name="sizeBytes">
        /// Example: 10240
        /// </param>
        /// <param name="md5"></param>
        /// <param name="sha256"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadExpertResponseDataZip(
            long? sizeBytes,
            string? md5,
            string? sha256)
        {
            this.SizeBytes = sizeBytes;
            this.Md5 = md5;
            this.Sha256 = sha256;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadExpertResponseDataZip" /> class.
        /// </summary>
        public UploadExpertResponseDataZip()
        {
        }

    }
}