
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 组织成员统计数据。
    /// </summary>
    public sealed partial class MemberStatistics
    {
        /// <summary>
        /// 总成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalMembers")]
        public int? TotalMembers { get; set; }

        /// <summary>
        /// 计费成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billableMembers")]
        public int? BillableMembers { get; set; }

        /// <summary>
        /// 管理员数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("adminMembers")]
        public int? AdminMembers { get; set; }

        /// <summary>
        /// 已购买席位数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("purchasedSeats")]
        public int? PurchasedSeats { get; set; }

        /// <summary>
        /// 剩余席位数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingSeats")]
        public int? RemainingSeats { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberStatistics" /> class.
        /// </summary>
        /// <param name="totalMembers">
        /// 总成员数。
        /// </param>
        /// <param name="billableMembers">
        /// 计费成员数。
        /// </param>
        /// <param name="adminMembers">
        /// 管理员数量。
        /// </param>
        /// <param name="purchasedSeats">
        /// 已购买席位数。
        /// </param>
        /// <param name="remainingSeats">
        /// 剩余席位数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberStatistics(
            int? totalMembers,
            int? billableMembers,
            int? adminMembers,
            int? purchasedSeats,
            int? remainingSeats)
        {
            this.TotalMembers = totalMembers;
            this.BillableMembers = billableMembers;
            this.AdminMembers = adminMembers;
            this.PurchasedSeats = purchasedSeats;
            this.RemainingSeats = remainingSeats;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberStatistics" /> class.
        /// </summary>
        public MemberStatistics()
        {
        }

    }
}