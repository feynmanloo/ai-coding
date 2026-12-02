
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 文件级别变更明细。
    /// </summary>
    public sealed partial class AiCodeTrackingChangeFile
    {
        /// <summary>
        /// 文件名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileName")]
        public string? FileName { get; set; }

        /// <summary>
        /// 文件扩展名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileExtension")]
        public string? FileExtension { get; set; }

        /// <summary>
        /// 文件新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("linesAdded")]
        public long? LinesAdded { get; set; }

        /// <summary>
        /// 文件删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("linesDeleted")]
        public long? LinesDeleted { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChangeFile" /> class.
        /// </summary>
        /// <param name="fileName">
        /// 文件名。
        /// </param>
        /// <param name="fileExtension">
        /// 文件扩展名。
        /// </param>
        /// <param name="linesAdded">
        /// 文件新增行数。
        /// </param>
        /// <param name="linesDeleted">
        /// 文件删除行数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeTrackingChangeFile(
            string? fileName,
            string? fileExtension,
            long? linesAdded,
            long? linesDeleted)
        {
            this.FileName = fileName;
            this.FileExtension = fileExtension;
            this.LinesAdded = linesAdded;
            this.LinesDeleted = linesDeleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChangeFile" /> class.
        /// </summary>
        public AiCodeTrackingChangeFile()
        {
        }

    }
}