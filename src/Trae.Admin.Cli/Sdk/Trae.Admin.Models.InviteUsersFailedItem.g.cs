
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InviteUsersFailedItem
    {
        /// <summary>
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 邀请失败的成员邮箱（即请求中传入的原始值）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 错误码。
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
        /// Initializes a new instance of the <see cref="InviteUsersFailedItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </param>
        /// <param name="email">
        /// 邀请失败的成员邮箱（即请求中传入的原始值）。
        /// </param>
        /// <param name="code">
        /// 错误码。
        /// </param>
        /// <param name="message">
        /// 失败原因。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InviteUsersFailedItem(
            int? index,
            string? email,
            int? code,
            string? message)
        {
            this.Index = index;
            this.Email = email;
            this.Code = code;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersFailedItem" /> class.
        /// </summary>
        public InviteUsersFailedItem()
        {
        }

    }
}