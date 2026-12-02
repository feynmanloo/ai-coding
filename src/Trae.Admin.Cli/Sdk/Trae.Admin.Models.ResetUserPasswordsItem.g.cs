
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `email` 与 `user_id` 至少传入一个；同时传入时两者必须指向同一成员。
    /// </summary>
    public sealed partial class ResetUserPasswordsItem
    {
        /// <summary>
        /// 条件必填（与 `user_id` 至少传一个）。成员的邮箱地址，不区分大小写。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 条件必填（与 `email` 至少传一个）。成员的用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 新的密码：长度至少 8 位；不能包含空白字符；大写字母、小写字母、数字、特殊字符四类中至少包含三类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Password { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsItem" /> class.
        /// </summary>
        /// <param name="password">
        /// 新的密码：长度至少 8 位；不能包含空白字符；大写字母、小写字母、数字、特殊字符四类中至少包含三类。
        /// </param>
        /// <param name="email">
        /// 条件必填（与 `user_id` 至少传一个）。成员的邮箱地址，不区分大小写。
        /// </param>
        /// <param name="userId">
        /// 条件必填（与 `email` 至少传一个）。成员的用户 ID。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResetUserPasswordsItem(
            string password,
            string? email,
            string? userId)
        {
            this.Email = email;
            this.UserId = userId;
            this.Password = password;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsItem" /> class.
        /// </summary>
        public ResetUserPasswordsItem()
        {
        }

    }
}