
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员在某计费周期的席位·月消耗。
    /// </summary>
    public sealed partial class UsageSeatMonthUsage
    {
        /// <summary>
        /// 组织成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 计费周期开始时间，RFC 3339 / ISO 8601 格式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodStart")]
        public global::System.DateTime? PeriodStart { get; set; }

        /// <summary>
        /// 计费周期结束时间，RFC 3339 / ISO 8601 格式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodEnd")]
        public global::System.DateTime? PeriodEnd { get; set; }

        /// <summary>
        /// 该成员该周期原始消耗的席位·月。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consumedSeatMonths")]
        public double? ConsumedSeatMonths { get; set; }

        /// <summary>
        /// 该成员该周期已返还（且可归因到原席位和原周期）的席位·月。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refundedSeatMonths")]
        public double? RefundedSeatMonths { get; set; }

        /// <summary>
        /// 该成员该周期实际净消耗的席位·月，`max(consumedSeatMonths - refundedSeatMonths, 0)`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("netSeatMonths")]
        public double? NetSeatMonths { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSeatMonthUsage" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 组织成员 ID。
        /// </param>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="periodStart">
        /// 计费周期开始时间，RFC 3339 / ISO 8601 格式。
        /// </param>
        /// <param name="periodEnd">
        /// 计费周期结束时间，RFC 3339 / ISO 8601 格式。
        /// </param>
        /// <param name="consumedSeatMonths">
        /// 该成员该周期原始消耗的席位·月。
        /// </param>
        /// <param name="refundedSeatMonths">
        /// 该成员该周期已返还（且可归因到原席位和原周期）的席位·月。
        /// </param>
        /// <param name="netSeatMonths">
        /// 该成员该周期实际净消耗的席位·月，`max(consumedSeatMonths - refundedSeatMonths, 0)`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSeatMonthUsage(
            string? memberId,
            string? userId,
            global::System.DateTime? periodStart,
            global::System.DateTime? periodEnd,
            double? consumedSeatMonths,
            double? refundedSeatMonths,
            double? netSeatMonths)
        {
            this.MemberId = memberId;
            this.UserId = userId;
            this.PeriodStart = periodStart;
            this.PeriodEnd = periodEnd;
            this.ConsumedSeatMonths = consumedSeatMonths;
            this.RefundedSeatMonths = refundedSeatMonths;
            this.NetSeatMonths = netSeatMonths;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSeatMonthUsage" /> class.
        /// </summary>
        public UsageSeatMonthUsage()
        {
        }

    }
}