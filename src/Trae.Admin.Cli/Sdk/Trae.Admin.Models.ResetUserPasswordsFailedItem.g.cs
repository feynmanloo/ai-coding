
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResetUserPasswordsFailedItem
    {
        /// <summary>
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 若在请求中传入了成员的邮箱，则返回该邮箱，否则省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 若在请求中传入了成员的用户 ID，则返回该用户 ID，否则省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 错误码（如 30019 密码格式不合法）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public int? Code { get; set; }

        /// <summary>
        /// 失败原因。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsFailedItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </param>
        /// <param name="email">
        /// 若在请求中传入了成员的邮箱，则返回该邮箱，否则省略。
        /// </param>
        /// <param name="userId">
        /// 若在请求中传入了成员的用户 ID，则返回该用户 ID，否则省略。
        /// </param>
        /// <param name="code">
        /// 错误码（如 30019 密码格式不合法）。
        /// </param>
        /// <param name="message">
        /// 失败原因。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResetUserPasswordsFailedItem(
            int? index,
            string? email,
            string? userId,
            int? code,
            string? message)
        {
            this.Index = index;
            this.Email = email;
            this.UserId = userId;
            this.Code = code;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsFailedItem" /> class.
        /// </summary>
        public ResetUserPasswordsFailedItem()
        {
        }

    }
}