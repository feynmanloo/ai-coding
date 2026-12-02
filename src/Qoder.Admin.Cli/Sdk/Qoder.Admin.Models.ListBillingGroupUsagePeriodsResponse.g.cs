
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListBillingGroupUsagePeriodsResponse
    {
        /// <summary>
        /// 统计期间列表，按从新到旧排序。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periods")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupPeriod>? Periods { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingGroupUsagePeriodsResponse" /> class.
        /// </summary>
        /// <param name="periods">
        /// 统计期间列表，按从新到旧排序。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBillingGroupUsagePeriodsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupPeriod>? periods)
        {
            this.Periods = periods;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingGroupUsagePeriodsResponse" /> class.
        /// </summary>
        public ListBillingGroupUsagePeriodsResponse()
        {
        }

    }
}