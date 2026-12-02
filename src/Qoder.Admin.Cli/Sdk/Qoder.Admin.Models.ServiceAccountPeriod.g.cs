
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号用量账期，包含开始时间、不包含结束时间。时间为 UTC RFC 3339，保留原有小数秒（最多 9 位），请原样回传。
    /// </summary>
    public sealed partial class ServiceAccountPeriod
    {
        /// <summary>
        /// 账期开始时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodStart")]
        public global::System.DateTime? PeriodStart { get; set; }

        /// <summary>
        /// 账期结束时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodEnd")]
        public global::System.DateTime? PeriodEnd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountPeriod" /> class.
        /// </summary>
        /// <param name="periodStart">
        /// 账期开始时间。
        /// </param>
        /// <param name="periodEnd">
        /// 账期结束时间。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountPeriod(
            global::System.DateTime? periodStart,
            global::System.DateTime? periodEnd)
        {
            this.PeriodStart = periodStart;
            this.PeriodEnd = periodEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountPeriod" /> class.
        /// </summary>
        public ServiceAccountPeriod()
        {
        }

    }
}