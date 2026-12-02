
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 内容包的短期下载地址信息。
    /// </summary>
    public sealed partial class MarketExtensionDownload
    {
        /// <summary>
        /// 企业内容ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extensionId")]
        public string? ExtensionId { get; set; }

        /// <summary>
        /// 版本。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 短期下载URL；请勿缓存或公开转发。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("downloadUrl")]
        public string? DownloadUrl { get; set; }

        /// <summary>
        /// URL 过期时间，RFC3339。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 包文件哈希。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileHash")]
        public string? FileHash { get; set; }

        /// <summary>
        /// 包大小，单位字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileSize")]
        public long? FileSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionDownload" /> class.
        /// </summary>
        /// <param name="extensionId">
        /// 企业内容ID。
        /// </param>
        /// <param name="version">
        /// 版本。
        /// </param>
        /// <param name="downloadUrl">
        /// 短期下载URL；请勿缓存或公开转发。
        /// </param>
        /// <param name="expiresAt">
        /// URL 过期时间，RFC3339。
        /// </param>
        /// <param name="fileHash">
        /// 包文件哈希。
        /// </param>
        /// <param name="fileSize">
        /// 包大小，单位字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionDownload(
            string? extensionId,
            string? version,
            string? downloadUrl,
            global::System.DateTime? expiresAt,
            string? fileHash,
            long? fileSize)
        {
            this.ExtensionId = extensionId;
            this.Version = version;
            this.DownloadUrl = downloadUrl;
            this.ExpiresAt = expiresAt;
            this.FileHash = fileHash;
            this.FileSize = fileSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionDownload" /> class.
        /// </summary>
        public MarketExtensionDownload()
        {
        }

    }
}