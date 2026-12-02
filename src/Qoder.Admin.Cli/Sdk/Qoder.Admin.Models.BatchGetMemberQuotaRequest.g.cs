
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchGetMemberQuotaRequest
    {
        /// <summary>
        /// 需要查询用量的成员列表，1–100 个非空成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberIds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> MemberIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetMemberQuotaRequest" /> class.
        /// </summary>
        /// <param name="memberIds">
        /// 需要查询用量的成员列表，1–100 个非空成员 ID。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchGetMemberQuotaRequest(
            global::System.Collections.Generic.IList<string> memberIds)
        {
            this.MemberIds = memberIds ?? throw new global::System.ArgumentNullException(nameof(memberIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetMemberQuotaRequest" /> class.
        /// </summary>
        public BatchGetMemberQuotaRequest()
        {
        }

    }
}