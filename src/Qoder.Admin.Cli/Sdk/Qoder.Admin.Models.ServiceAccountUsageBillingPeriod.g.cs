
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号用量账期，包含开始时间、不包含结束时间。
    /// </summary>
    public sealed partial class ServiceAccountUsageBillingPeriod
    {
        /// <summary>
        /// 账期开始时间，UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传，不要截断小数秒（因此未声明 date-time 格式，以免客户端解析丢失精度）。<br/>
        /// Example: 2026-09-01T00:00:00.123456789Z
        /// </summary>
        /// <example>2026-09-01T00:00:00.123456789Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodStart")]
        public string? PeriodStart { get; set; }

        /// <summary>
        /// 账期结束时间（不含），UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传，不要截断小数秒。<br/>
        /// Example: 2026-10-01T00:00:00.123456789Z
        /// </summary>
        /// <example>2026-10-01T00:00:00.123456789Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodEnd")]
        public string? PeriodEnd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountUsageBillingPeriod" /> class.
        /// </summary>
        /// <param name="periodStart">
        /// 账期开始时间，UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传，不要截断小数秒（因此未声明 date-time 格式，以免客户端解析丢失精度）。<br/>
        /// Example: 2026-09-01T00:00:00.123456789Z
        /// </param>
        /// <param name="periodEnd">
        /// 账期结束时间（不含），UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传，不要截断小数秒。<br/>
        /// Example: 2026-10-01T00:00:00.123456789Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountUsageBillingPeriod(
            string? periodStart,
            string? periodEnd)
        {
            this.PeriodStart = periodStart;
            this.PeriodEnd = periodEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountUsageBillingPeriod" /> class.
        /// </summary>
        public ServiceAccountUsageBillingPeriod()
        {
        }

    }
}