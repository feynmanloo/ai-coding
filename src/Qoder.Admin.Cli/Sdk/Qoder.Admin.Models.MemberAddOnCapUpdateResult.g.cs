
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MemberAddOnCapUpdateResult
    {
        /// <summary>
        /// 成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 更新前的额度上限；之前无限制时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previousAddOnCap")]
        public long? PreviousAddOnCap { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAddOnCapUpdateResult" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 成员 ID。
        /// </param>
        /// <param name="previousAddOnCap">
        /// 更新前的额度上限；之前无限制时不返回。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberAddOnCapUpdateResult(
            string? memberId,
            long? previousAddOnCap)
        {
            this.MemberId = memberId;
            this.PreviousAddOnCap = previousAddOnCap;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAddOnCapUpdateResult" /> class.
        /// </summary>
        public MemberAddOnCapUpdateResult()
        {
        }

    }
}