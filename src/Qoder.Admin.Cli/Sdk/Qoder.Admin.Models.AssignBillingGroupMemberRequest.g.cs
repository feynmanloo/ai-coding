
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AssignBillingGroupMemberRequest
    {
        /// <summary>
        /// 组织成员对应的用户 UUID（非组织成员 ID）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// 目标计费组 ID，或 `unassigned`（清除明确归属）。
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
        /// Initializes a new instance of the <see cref="AssignBillingGroupMemberRequest" /> class.
        /// </summary>
        /// <param name="userId">
        /// 组织成员对应的用户 UUID（非组织成员 ID）。
        /// </param>
        /// <param name="billingGroupId">
        /// 目标计费组 ID，或 `unassigned`（清除明确归属）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AssignBillingGroupMemberRequest(
            string userId,
            string billingGroupId)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.BillingGroupId = billingGroupId ?? throw new global::System.ArgumentNullException(nameof(billingGroupId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignBillingGroupMemberRequest" /> class.
        /// </summary>
        public AssignBillingGroupMemberRequest()
        {
        }

    }
}