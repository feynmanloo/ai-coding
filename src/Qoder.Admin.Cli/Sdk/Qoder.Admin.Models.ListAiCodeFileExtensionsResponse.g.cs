
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 文件扩展名统计列表。
    /// </summary>
    public sealed partial class ListAiCodeFileExtensionsResponse
    {
        /// <summary>
        /// 文件扩展名列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileExtensions")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeFileExtensionStat>? FileExtensions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeFileExtensionsResponse" /> class.
        /// </summary>
        /// <param name="fileExtensions">
        /// 文件扩展名列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAiCodeFileExtensionsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeFileExtensionStat>? fileExtensions)
        {
            this.FileExtensions = fileExtensions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeFileExtensionsResponse" /> class.
        /// </summary>
        public ListAiCodeFileExtensionsResponse()
        {
        }

    }
}