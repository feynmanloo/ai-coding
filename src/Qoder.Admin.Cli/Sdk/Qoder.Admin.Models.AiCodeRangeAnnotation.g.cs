
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 文件级 AI 归因注解。
    /// </summary>
    public sealed partial class AiCodeRangeAnnotation
    {
        /// <summary>
        /// 文件路径。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filePath")]
        public string? FilePath { get; set; }

        /// <summary>
        /// AI 会话贡献分组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotationGroup>? Groups { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRangeAnnotation" /> class.
        /// </summary>
        /// <param name="filePath">
        /// 文件路径。
        /// </param>
        /// <param name="groups">
        /// AI 会话贡献分组。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeRangeAnnotation(
            string? filePath,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeRangeAnnotationGroup>? groups)
        {
            this.FilePath = filePath;
            this.Groups = groups;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRangeAnnotation" /> class.
        /// </summary>
        public AiCodeRangeAnnotation()
        {
        }

    }
}