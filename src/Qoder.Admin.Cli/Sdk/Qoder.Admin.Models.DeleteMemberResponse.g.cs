
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteMemberResponse
    {
        /// <summary>
        /// 被删除成员的 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 该成员在当前计费周期内是否有使用量（影响席位释放时间：有使用量时需等到周期结束，否则可立即释放）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasBillingCycleUsage")]
        public bool? HasBillingCycleUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteMemberResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// 被删除成员的 ID。
        /// </param>
        /// <param name="hasBillingCycleUsage">
        /// 该成员在当前计费周期内是否有使用量（影响席位释放时间：有使用量时需等到周期结束，否则可立即释放）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteMemberResponse(
            string? id,
            bool? hasBillingCycleUsage)
        {
            this.Id = id;
            this.HasBillingCycleUsage = hasBillingCycleUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteMemberResponse" /> class.
        /// </summary>
        public DeleteMemberResponse()
        {
        }

    }
}