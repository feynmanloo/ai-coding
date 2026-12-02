
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetResourcesOverviewResponseDataItem
    {
        /// <summary>
        /// 资源类型。credit=积分；license=席位<br/>
        /// Example: credit
        /// </summary>
        /// <example>credit</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourceType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetResourcesOverviewResponseDataItemResourceTypeJsonConverter))]
        public global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType? ResourceType { get; set; }

        /// <summary>
        /// 单位。credit / seat<br/>
        /// Example: credit
        /// </summary>
        /// <example>credit</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// 当前有效资源总量。等于各 sources[].total 之和。<br/>
        /// 已用完的加量包/赠送包不计入。<br/>
        /// Example: 4400000
        /// </summary>
        /// <example>4400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 已使用量。等于各 sources[].used 之和<br/>
        /// Example: 4080000
        /// </summary>
        /// <example>4080000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("used")]
        public long? Used { get; set; }

        /// <summary>
        /// 剩余量。可用于预警与充值判断<br/>
        /// Example: 320000
        /// </summary>
        /// <example>320000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remaining")]
        public long? Remaining { get; set; }

        /// <summary>
        /// 剩余比例，[0,1]，保留 4 位小数；total&lt;=0 时为 0<br/>
        /// Example: 0.0727
        /// </summary>
        /// <example>0.0727</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingRatio")]
        public double? RemainingRatio { get; set; }

        /// <summary>
        /// 资源有效期（RFC3339）。多来源时取最晚到期时间；无法确定时该字段省略<br/>
        /// Example: 2027-03-24T17:10:25+08:00
        /// </summary>
        /// <example>2027-03-24T17:10:25+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// 查询时间（RFC3339），供判断数据新鲜度<br/>
        /// Example: 2026-09-13T16:59:37+08:00
        /// </summary>
        /// <example>2026-09-13T16:59:37+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("queriedAt")]
        public string? QueriedAt { get; set; }

        /// <summary>
        /// 已生效来源拆分。**仅 credit 返回**；license 不返回该字段
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSource>? Sources { get; set; }

        /// <summary>
        /// 待生效来源，**不计入当前余额**。逐条返回，按生效时间升序
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upcomingSources")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemUpcomingSource>? UpcomingSources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItem" /> class.
        /// </summary>
        /// <param name="resourceType">
        /// 资源类型。credit=积分；license=席位<br/>
        /// Example: credit
        /// </param>
        /// <param name="unit">
        /// 单位。credit / seat<br/>
        /// Example: credit
        /// </param>
        /// <param name="total">
        /// 当前有效资源总量。等于各 sources[].total 之和。<br/>
        /// 已用完的加量包/赠送包不计入。<br/>
        /// Example: 4400000
        /// </param>
        /// <param name="used">
        /// 已使用量。等于各 sources[].used 之和<br/>
        /// Example: 4080000
        /// </param>
        /// <param name="remaining">
        /// 剩余量。可用于预警与充值判断<br/>
        /// Example: 320000
        /// </param>
        /// <param name="remainingRatio">
        /// 剩余比例，[0,1]，保留 4 位小数；total&lt;=0 时为 0<br/>
        /// Example: 0.0727
        /// </param>
        /// <param name="expiresAt">
        /// 资源有效期（RFC3339）。多来源时取最晚到期时间；无法确定时该字段省略<br/>
        /// Example: 2027-03-24T17:10:25+08:00
        /// </param>
        /// <param name="queriedAt">
        /// 查询时间（RFC3339），供判断数据新鲜度<br/>
        /// Example: 2026-09-13T16:59:37+08:00
        /// </param>
        /// <param name="sources">
        /// 已生效来源拆分。**仅 credit 返回**；license 不返回该字段
        /// </param>
        /// <param name="upcomingSources">
        /// 待生效来源，**不计入当前余额**。逐条返回，按生效时间升序
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetResourcesOverviewResponseDataItem(
            global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemResourceType? resourceType,
            string? unit,
            long? total,
            long? used,
            long? remaining,
            double? remainingRatio,
            string? expiresAt,
            string? queriedAt,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemSource>? sources,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItemUpcomingSource>? upcomingSources)
        {
            this.ResourceType = resourceType;
            this.Unit = unit;
            this.Total = total;
            this.Used = used;
            this.Remaining = remaining;
            this.RemainingRatio = remainingRatio;
            this.ExpiresAt = expiresAt;
            this.QueriedAt = queriedAt;
            this.Sources = sources;
            this.UpcomingSources = upcomingSources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItem" /> class.
        /// </summary>
        public GetResourcesOverviewResponseDataItem()
        {
        }

    }
}