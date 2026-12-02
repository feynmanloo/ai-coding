
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetResourcesOverviewResponseDataItemSource
    {
        /// <summary>
        /// 来源类型。<br/>
        /// fixedPackage=订阅包（月固定用量）；<br/>
        /// additionalPackage=加量包；<br/>
        /// enterpriseGiftPackage=企业权益赠送包；<br/>
        /// userExclusiveGiftPackage=用户独享赠送包（暂未接入，保留占位）<br/>
        /// Example: fixedPackage
        /// </summary>
        /// <example>fixedPackage</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemSourceSourceTypeJsonConverter))]
        public global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType? SourceType { get; set; }

        /// <summary>
        /// Example: 4000000
        /// </summary>
        /// <example>4000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// Example: 4000000
        /// </summary>
        /// <example>4000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("used")]
        public long? Used { get; set; }

        /// <summary>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remaining")]
        public long? Remaining { get; set; }

        /// <summary>
        /// 当前周期开始时间（RFC3339，含）。**仅订阅包返回**<br/>
        /// Example: 2026-08-24T17:10:26+08:00
        /// </summary>
        /// <example>2026-08-24T17:10:26+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentPeriodStart")]
        public string? CurrentPeriodStart { get; set; }

        /// <summary>
        /// 当前周期结束时间（RFC3339，不含）。**仅订阅包返回**<br/>
        /// Example: 2026-09-24T17:10:26+08:00
        /// </summary>
        /// <example>2026-09-24T17:10:26+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentPeriodEnd")]
        public string? CurrentPeriodEnd { get; set; }

        /// <summary>
        /// 额度重置时刻（RFC3339），等于 currentPeriodEnd。**仅订阅包返回**<br/>
        /// Example: 2026-09-24T17:10:26+08:00
        /// </summary>
        /// <example>2026-09-24T17:10:26+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resetAt")]
        public string? ResetAt { get; set; }

        /// <summary>
        /// 生效时间（RFC3339）。**仅一次性包返回**，多包聚合取最早<br/>
        /// Example: 2026-03-30T09:40:34+08:00
        /// </summary>
        /// <example>2026-03-30T09:40:34+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("effectiveAt")]
        public string? EffectiveAt { get; set; }

        /// <summary>
        /// 到期时间（RFC3339）。**仅一次性包返回**，多包聚合取最晚<br/>
        /// Example: 2027-03-12T22:59:59+08:00
        /// </summary>
        /// <example>2027-03-12T22:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItemSource" /> class.
        /// </summary>
        /// <param name="sourceType">
        /// 来源类型。<br/>
        /// fixedPackage=订阅包（月固定用量）；<br/>
        /// additionalPackage=加量包；<br/>
        /// enterpriseGiftPackage=企业权益赠送包；<br/>
        /// userExclusiveGiftPackage=用户独享赠送包（暂未接入，保留占位）<br/>
        /// Example: fixedPackage
        /// </param>
        /// <param name="total">
        /// Example: 4000000
        /// </param>
        /// <param name="used">
        /// Example: 4000000
        /// </param>
        /// <param name="remaining">
        /// Example: 0
        /// </param>
        /// <param name="currentPeriodStart">
        /// 当前周期开始时间（RFC3339，含）。**仅订阅包返回**<br/>
        /// Example: 2026-08-24T17:10:26+08:00
        /// </param>
        /// <param name="currentPeriodEnd">
        /// 当前周期结束时间（RFC3339，不含）。**仅订阅包返回**<br/>
        /// Example: 2026-09-24T17:10:26+08:00
        /// </param>
        /// <param name="resetAt">
        /// 额度重置时刻（RFC3339），等于 currentPeriodEnd。**仅订阅包返回**<br/>
        /// Example: 2026-09-24T17:10:26+08:00
        /// </param>
        /// <param name="effectiveAt">
        /// 生效时间（RFC3339）。**仅一次性包返回**，多包聚合取最早<br/>
        /// Example: 2026-03-30T09:40:34+08:00
        /// </param>
        /// <param name="expiresAt">
        /// 到期时间（RFC3339）。**仅一次性包返回**，多包聚合取最晚<br/>
        /// Example: 2027-03-12T22:59:59+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetResourcesOverviewResponseDataItemSource(
            global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSourceSourceType? sourceType,
            long? total,
            long? used,
            long? remaining,
            string? currentPeriodStart,
            string? currentPeriodEnd,
            string? resetAt,
            string? effectiveAt,
            string? expiresAt)
        {
            this.SourceType = sourceType;
            this.Total = total;
            this.Used = used;
            this.Remaining = remaining;
            this.CurrentPeriodStart = currentPeriodStart;
            this.CurrentPeriodEnd = currentPeriodEnd;
            this.ResetAt = resetAt;
            this.EffectiveAt = effectiveAt;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItemSource" /> class.
        /// </summary>
        public GetResourcesOverviewResponseDataItemSource()
        {
        }

    }
}