
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseMetricsDownloadUrlV2ResponseData
    {
        /// <summary>
        /// 文件下载URL<br/>
        /// Example: https://exmaple.com/x
        /// </summary>
        /// <example>https://exmaple.com/x</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("downloadUrl")]
        public string? DownloadUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsDownloadUrlV2ResponseData" /> class.
        /// </summary>
        /// <param name="downloadUrl">
        /// 文件下载URL<br/>
        /// Example: https://exmaple.com/x
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseMetricsDownloadUrlV2ResponseData(
            string? downloadUrl)
        {
            this.DownloadUrl = downloadUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsDownloadUrlV2ResponseData" /> class.
        /// </summary>
        public GetEnterpriseMetricsDownloadUrlV2ResponseData()
        {
        }

    }
}