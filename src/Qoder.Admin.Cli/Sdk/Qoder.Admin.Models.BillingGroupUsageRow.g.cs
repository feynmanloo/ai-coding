
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 计费组用量汇总行，唯一维度为 `(billingGroupId, userId, periodStart, periodEnd)`。
    /// </summary>
    public sealed partial class BillingGroupUsageRow
    {
        /// <summary>
        /// 用量记录时捕获的计费组 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingGroupId")]
        public string? BillingGroupId { get; set; }

        /// <summary>
        /// 当前或最后保存的计费组名称；可解析软删除计费组，改名也会影响历史展示。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingGroupName")]
        public string? BillingGroupName { get; set; }

        /// <summary>
        /// 用量是否归属于 `Unassigned`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isUnassigned")]
        public bool? IsUnassigned { get; set; }

        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberName")]
        public string? MemberName { get; set; }

        /// <summary>
        /// 成员邮箱；可能为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 统计期间开始时间，ISO 8601 格式；用量行始终返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodStart")]
        public global::System.DateTime? PeriodStart { get; set; }

        /// <summary>
        /// 统计期间结束时间，ISO 8601 格式；用量行始终返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periodEnd")]
        public global::System.DateTime? PeriodEnd { get; set; }

        /// <summary>
        /// 该用量行的计费周期，例如 `monthly` 或 `yearly`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingCycle")]
        public string? BillingCycle { get; set; }

        /// <summary>
        /// 该统计期间内归属于该用户和计费组的 Credits。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedCredits")]
        public double? UsedCredits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupUsageRow" /> class.
        /// </summary>
        /// <param name="billingGroupId">
        /// 用量记录时捕获的计费组 ID。
        /// </param>
        /// <param name="billingGroupName">
        /// 当前或最后保存的计费组名称；可解析软删除计费组，改名也会影响历史展示。
        /// </param>
        /// <param name="isUnassigned">
        /// 用量是否归属于 `Unassigned`。
        /// </param>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="memberName">
        /// 成员名称。
        /// </param>
        /// <param name="email">
        /// 成员邮箱；可能为空。
        /// </param>
        /// <param name="periodStart">
        /// 统计期间开始时间，ISO 8601 格式；用量行始终返回。
        /// </param>
        /// <param name="periodEnd">
        /// 统计期间结束时间，ISO 8601 格式；用量行始终返回。
        /// </param>
        /// <param name="billingCycle">
        /// 该用量行的计费周期，例如 `monthly` 或 `yearly`。
        /// </param>
        /// <param name="usedCredits">
        /// 该统计期间内归属于该用户和计费组的 Credits。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingGroupUsageRow(
            string? billingGroupId,
            string? billingGroupName,
            bool? isUnassigned,
            string? userId,
            string? memberName,
            string? email,
            global::System.DateTime? periodStart,
            global::System.DateTime? periodEnd,
            string? billingCycle,
            double? usedCredits)
        {
            this.BillingGroupId = billingGroupId;
            this.BillingGroupName = billingGroupName;
            this.IsUnassigned = isUnassigned;
            this.UserId = userId;
            this.MemberName = memberName;
            this.Email = email;
            this.PeriodStart = periodStart;
            this.PeriodEnd = periodEnd;
            this.BillingCycle = billingCycle;
            this.UsedCredits = usedCredits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupUsageRow" /> class.
        /// </summary>
        public BillingGroupUsageRow()
        {
        }

    }
}