
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResetMemberPasswordRequest
    {
        /// <summary>
        /// 成员实际使用的登录邮箱，精确匹配。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// 8～72 个 ASCII 字符，包含大写、小写、数字和特殊字符；仅允许 `!` 至 `~`，不允许空格。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("newPassword")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NewPassword { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetMemberPasswordRequest" /> class.
        /// </summary>
        /// <param name="email">
        /// 成员实际使用的登录邮箱，精确匹配。
        /// </param>
        /// <param name="newPassword">
        /// 8～72 个 ASCII 字符，包含大写、小写、数字和特殊字符；仅允许 `!` 至 `~`，不允许空格。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResetMemberPasswordRequest(
            string email,
            string newPassword)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.NewPassword = newPassword;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetMemberPasswordRequest" /> class.
        /// </summary>
        public ResetMemberPasswordRequest()
        {
        }

    }
}