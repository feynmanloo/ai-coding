
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// License 概览
    /// </summary>
    public sealed partial class GetLicenseOverviewResponseData
    {
        /// <summary>
        /// 企业总 License 数（席位数）<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLicense")]
        public long? TotalLicense { get; set; }

        /// <summary>
        /// 已使用的 License 数<br/>
        /// Example: 42
        /// </summary>
        /// <example>42</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedLicense")]
        public long? UsedLicense { get; set; }

        /// <summary>
        /// 剩余可用 License 数<br/>
        /// Example: 58
        /// </summary>
        /// <example>58</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingLicense")]
        public long? RemainingLicense { get; set; }

        /// <summary>
        /// 过期时间（RFC3339）；未设置时为空串<br/>
        /// Example: 2026-12-31T23:59:59+08:00
        /// </summary>
        /// <example>2026-12-31T23:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationDate")]
        public global::System.DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetLicenseOverviewResponseData" /> class.
        /// </summary>
        /// <param name="totalLicense">
        /// 企业总 License 数（席位数）<br/>
        /// Example: 100
        /// </param>
        /// <param name="usedLicense">
        /// 已使用的 License 数<br/>
        /// Example: 42
        /// </param>
        /// <param name="remainingLicense">
        /// 剩余可用 License 数<br/>
        /// Example: 58
        /// </param>
        /// <param name="expirationDate">
        /// 过期时间（RFC3339）；未设置时为空串<br/>
        /// Example: 2026-12-31T23:59:59+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetLicenseOverviewResponseData(
            long? totalLicense,
            long? usedLicense,
            long? remainingLicense,
            global::System.DateTime? expirationDate)
        {
            this.TotalLicense = totalLicense;
            this.UsedLicense = usedLicense;
            this.RemainingLicense = remainingLicense;
            this.ExpirationDate = expirationDate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetLicenseOverviewResponseData" /> class.
        /// </summary>
        public GetLicenseOverviewResponseData()
        {
        }

    }
}