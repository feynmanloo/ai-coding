
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseLicenseResponseData
    {
        /// <summary>
        /// 授权席位总数<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("seatSize")]
        public int? SeatSize { get; set; }

        /// <summary>
        /// 已使用席位数量<br/>
        /// Example: 50
        /// </summary>
        /// <example>50</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("seatUsed")]
        public int? SeatUsed { get; set; }

        /// <summary>
        /// 已启用的插件数量<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginEnabledNum")]
        public int? PluginEnabledNum { get; set; }

        /// <summary>
        /// 授权过期时间<br/>
        /// Example: 2025-12-31T23:59:59Z
        /// </summary>
        /// <example>2025-12-31T23:59:59Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("licenseExpireAt")]
        public string? LicenseExpireAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseLicenseResponseData" /> class.
        /// </summary>
        /// <param name="seatSize">
        /// 授权席位总数<br/>
        /// Example: 100
        /// </param>
        /// <param name="seatUsed">
        /// 已使用席位数量<br/>
        /// Example: 50
        /// </param>
        /// <param name="pluginEnabledNum">
        /// 已启用的插件数量<br/>
        /// Example: 10
        /// </param>
        /// <param name="licenseExpireAt">
        /// 授权过期时间<br/>
        /// Example: 2025-12-31T23:59:59Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseLicenseResponseData(
            int? seatSize,
            int? seatUsed,
            int? pluginEnabledNum,
            string? licenseExpireAt)
        {
            this.SeatSize = seatSize;
            this.SeatUsed = seatUsed;
            this.PluginEnabledNum = pluginEnabledNum;
            this.LicenseExpireAt = licenseExpireAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseLicenseResponseData" /> class.
        /// </summary>
        public GetEnterpriseLicenseResponseData()
        {
        }

    }
}