
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员 Add-On Cap 设置结果。
    /// </summary>
    public sealed partial class MemberAddOnCap
    {
        /// <summary>
        /// 成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 成员邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 当前额度上限，`null` 表示不限制。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addOnCap")]
        public long? AddOnCap { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAddOnCap" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 成员 ID。
        /// </param>
        /// <param name="email">
        /// 成员邮箱。
        /// </param>
        /// <param name="addOnCap">
        /// 当前额度上限，`null` 表示不限制。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberAddOnCap(
            string? memberId,
            string? email,
            long? addOnCap)
        {
            this.MemberId = memberId;
            this.Email = email;
            this.AddOnCap = addOnCap;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAddOnCap" /> class.
        /// </summary>
        public MemberAddOnCap()
        {
        }

    }
}