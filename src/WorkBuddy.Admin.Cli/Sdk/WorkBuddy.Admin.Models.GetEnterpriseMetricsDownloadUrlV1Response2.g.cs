
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseMetricsDownloadUrlV1Response2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1ResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsDownloadUrlV1Response2" /> class.
        /// </summary>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseMetricsDownloadUrlV1Response2(
            global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV1ResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseMetricsDownloadUrlV1Response2" /> class.
        /// </summary>
        public GetEnterpriseMetricsDownloadUrlV1Response2()
        {
        }

    }
}