
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 统计期间，左闭右开区间：包含 `periodStart`，不包含 `periodEnd`。
    /// </summary>
    public sealed partial class BillingGroupPeriod
    {
        /// <summary>
        /// 统计期间开始时间，ISO 8601 格式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodStart")]
        public global::System.DateTime? PeriodStart { get; set; }

        /// <summary>
        /// 统计期间结束时间，ISO 8601 格式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodEnd")]
        public global::System.DateTime? PeriodEnd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupPeriod" /> class.
        /// </summary>
        /// <param name="periodStart">
        /// 统计期间开始时间，ISO 8601 格式。
        /// </param>
        /// <param name="periodEnd">
        /// 统计期间结束时间，ISO 8601 格式。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingGroupPeriod(
            global::System.DateTime? periodStart,
            global::System.DateTime? periodEnd)
        {
            this.PeriodStart = periodStart;
            this.PeriodEnd = periodEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupPeriod" /> class.
        /// </summary>
        public BillingGroupPeriod()
        {
        }

    }
}