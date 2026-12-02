
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetBillingGroupLimitRequest
    {
        /// <summary>
        /// 统计期间共享 Credits 上限：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LimitAmount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetBillingGroupLimitRequest" /> class.
        /// </summary>
        /// <param name="limitAmount">
        /// 统计期间共享 Credits 上限：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetBillingGroupLimitRequest(
            double limitAmount)
        {
            this.LimitAmount = limitAmount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetBillingGroupLimitRequest" /> class.
        /// </summary>
        public SetBillingGroupLimitRequest()
        {
        }

    }
}