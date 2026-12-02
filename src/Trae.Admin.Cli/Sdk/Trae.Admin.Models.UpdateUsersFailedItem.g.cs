
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsersFailedItem
    {
        /// <summary>
        /// 失败成员在请求 `users` 数组中的索引，从 0 开始。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 更新失败成员的邮箱。若仅为该成员传入了 `user_id`，该字段为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 更新失败成员的 ID。未成功定位到成员的失败项（如参数校验失败或邮箱未命中）可能省略该字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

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
        /// Initializes a new instance of the <see cref="UpdateUsersFailedItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 失败成员在请求 `users` 数组中的索引，从 0 开始。
        /// </param>
        /// <param name="email">
        /// 更新失败成员的邮箱。若仅为该成员传入了 `user_id`，该字段为空。
        /// </param>
        /// <param name="userId">
        /// 更新失败成员的 ID。未成功定位到成员的失败项（如参数校验失败或邮箱未命中）可能省略该字段。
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
        public UpdateUsersFailedItem(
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
        /// Initializes a new instance of the <see cref="UpdateUsersFailedItem" /> class.
        /// </summary>
        public UpdateUsersFailedItem()
        {
        }

    }
}