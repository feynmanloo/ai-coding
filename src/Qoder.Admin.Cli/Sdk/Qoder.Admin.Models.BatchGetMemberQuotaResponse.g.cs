
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchGetMemberQuotaResponse
    {
        /// <summary>
        /// 成员用量结果列表，顺序与请求 `memberIds` 一致（重复 ID 也按原顺序返回）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quotas")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.BatchMemberQuota>? Quotas { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetMemberQuotaResponse" /> class.
        /// </summary>
        /// <param name="quotas">
        /// 成员用量结果列表，顺序与请求 `memberIds` 一致（重复 ID 也按原顺序返回）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchGetMemberQuotaResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.BatchMemberQuota>? quotas)
        {
            this.Quotas = quotas;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetMemberQuotaResponse" /> class.
        /// </summary>
        public BatchGetMemberQuotaResponse()
        {
        }

    }
}