
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 批量处理中单个失败成员的明细。
    /// </summary>
    public sealed partial class BillingGroupResolveFailure
    {
        /// <summary>
        /// 失败的用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 失败原因：`not_found` 用户不存在；`not_in_org` 用户当前不是该组织成员；`not_unassigned` 成员已经属于正式计费组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.BillingGroupResolveFailureReasonJsonConverter))]
        public global::Qoder.Admin.BillingGroupResolveFailureReason? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupResolveFailure" /> class.
        /// </summary>
        /// <param name="userId">
        /// 失败的用户 ID。
        /// </param>
        /// <param name="reason">
        /// 失败原因：`not_found` 用户不存在；`not_in_org` 用户当前不是该组织成员；`not_unassigned` 成员已经属于正式计费组。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingGroupResolveFailure(
            string? userId,
            global::Qoder.Admin.BillingGroupResolveFailureReason? reason)
        {
            this.UserId = userId;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupResolveFailure" /> class.
        /// </summary>
        public BillingGroupResolveFailure()
        {
        }

    }
}