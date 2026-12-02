
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUsageDefaultQuotaResponse2
    {
        /// <summary>
        /// 企业默认额度信息
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageDefaultQuotaResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 企业默认额度信息
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUsageDefaultQuotaResponse2(
            global::WorkBuddy.Admin.GetUsageDefaultQuotaResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageDefaultQuotaResponse2" /> class.
        /// </summary>
        public GetUsageDefaultQuotaResponse2()
        {
        }

    }
}