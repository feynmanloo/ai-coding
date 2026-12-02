
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddUsersFailedItem
    {
        /// <summary>
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 添加失败的成员的邮箱地址。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 预留字段；当前版本的失败项通常不返回，客户端不得依赖。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 错误码（见错误码文档，如 30001 邮箱已存在）。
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
        /// Initializes a new instance of the <see cref="AddUsersFailedItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 失败成员在请求 `users` 数组中的下标，从 0 开始。
        /// </param>
        /// <param name="email">
        /// 添加失败的成员的邮箱地址。
        /// </param>
        /// <param name="userId">
        /// 预留字段；当前版本的失败项通常不返回，客户端不得依赖。
        /// </param>
        /// <param name="code">
        /// 错误码（见错误码文档，如 30001 邮箱已存在）。
        /// </param>
        /// <param name="message">
        /// 失败原因。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddUsersFailedItem(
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
        /// Initializes a new instance of the <see cref="AddUsersFailedItem" /> class.
        /// </summary>
        public AddUsersFailedItem()
        {
        }

    }
}