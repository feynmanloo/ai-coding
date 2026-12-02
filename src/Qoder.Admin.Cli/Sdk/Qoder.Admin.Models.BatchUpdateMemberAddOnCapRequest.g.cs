
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchUpdateMemberAddOnCapRequest
    {
        /// <summary>
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addOnCap")]
        public long? AddOnCap { get; set; }

        /// <summary>
        /// 需要更新的成员 ID 列表，1～100 个非空字符串。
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
        /// Initializes a new instance of the <see cref="BatchUpdateMemberAddOnCapRequest" /> class.
        /// </summary>
        /// <param name="memberIds">
        /// 需要更新的成员 ID 列表，1～100 个非空字符串。
        /// </param>
        /// <param name="addOnCap">
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchUpdateMemberAddOnCapRequest(
            global::System.Collections.Generic.IList<string> memberIds,
            long? addOnCap)
        {
            this.AddOnCap = addOnCap;
            this.MemberIds = memberIds ?? throw new global::System.ArgumentNullException(nameof(memberIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateMemberAddOnCapRequest" /> class.
        /// </summary>
        public BatchUpdateMemberAddOnCapRequest()
        {
        }

    }
}