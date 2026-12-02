
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResolveBillingGroupsRequest
    {
        /// <summary>
        /// 要从 `Unassigned` 移出的用户 ID，1–100 个，不应包含重复值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> UserIds { get; set; }

        /// <summary>
        /// 目标正式计费组 ID，不能为 `unassigned`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingGroupId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingGroupId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolveBillingGroupsRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 要从 `Unassigned` 移出的用户 ID，1–100 个，不应包含重复值。
        /// </param>
        /// <param name="billingGroupId">
        /// 目标正式计费组 ID，不能为 `unassigned`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResolveBillingGroupsRequest(
            global::System.Collections.Generic.IList<string> userIds,
            string billingGroupId)
        {
            this.UserIds = userIds ?? throw new global::System.ArgumentNullException(nameof(userIds));
            this.BillingGroupId = billingGroupId ?? throw new global::System.ArgumentNullException(nameof(billingGroupId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolveBillingGroupsRequest" /> class.
        /// </summary>
        public ResolveBillingGroupsRequest()
        {
        }

    }
}