
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号用量可选账期列表，最新账期在前。
    /// </summary>
    public sealed partial class ListServiceAccountUsagePeriodsResponse
    {
        /// <summary>
        /// 账期列表；没有可选账期时为空数组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("periods")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageBillingPeriod>? Periods { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountUsagePeriodsResponse" /> class.
        /// </summary>
        /// <param name="periods">
        /// 账期列表；没有可选账期时为空数组。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListServiceAccountUsagePeriodsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ServiceAccountUsageBillingPeriod>? periods)
        {
            this.Periods = periods;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListServiceAccountUsagePeriodsResponse" /> class.
        /// </summary>
        public ListServiceAccountUsagePeriodsResponse()
        {
        }

    }
}