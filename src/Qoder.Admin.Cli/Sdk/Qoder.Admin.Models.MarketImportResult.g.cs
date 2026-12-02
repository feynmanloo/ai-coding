
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 公共市场内容导入结果。需要完整内容时再获取详情。
    /// </summary>
    public sealed partial class MarketImportResult
    {
        /// <summary>
        /// 导入后企业内容ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extensionId")]
        public string? ExtensionId { get; set; }

        /// <summary>
        /// 公共市场源内容ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceId")]
        public string? SourceId { get; set; }

        /// <summary>
        /// 导入内容名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 导入内容版本。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketImportResult" /> class.
        /// </summary>
        /// <param name="extensionId">
        /// 导入后企业内容ID。
        /// </param>
        /// <param name="sourceId">
        /// 公共市场源内容ID。
        /// </param>
        /// <param name="name">
        /// 导入内容名称。
        /// </param>
        /// <param name="version">
        /// 导入内容版本。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketImportResult(
            string? extensionId,
            string? sourceId,
            string? name,
            string? version)
        {
            this.ExtensionId = extensionId;
            this.SourceId = sourceId;
            this.Name = name;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketImportResult" /> class.
        /// </summary>
        public MarketImportResult()
        {
        }

    }
}