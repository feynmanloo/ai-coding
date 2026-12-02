
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResolveBillingGroupsResponse
    {
        /// <summary>
        /// 成功移入的成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("succeeded")]
        public int? Succeeded { get; set; }

        /// <summary>
        /// 失败明细。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupResolveFailure>? Failed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolveBillingGroupsResponse" /> class.
        /// </summary>
        /// <param name="succeeded">
        /// 成功移入的成员数。
        /// </param>
        /// <param name="failed">
        /// 失败明细。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResolveBillingGroupsResponse(
            int? succeeded,
            global::System.Collections.Generic.IList<global::Qoder.Admin.BillingGroupResolveFailure>? failed)
        {
            this.Succeeded = succeeded;
            this.Failed = failed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolveBillingGroupsResponse" /> class.
        /// </summary>
        public ResolveBillingGroupsResponse()
        {
        }

    }
}