
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteUsersFailedItem
    {
        /// <summary>
        /// 删除失败的成员标识。通过 `emails` 指定成员时返回原始邮箱；通过 `user_ids` 指定成员且未找到成员时，返回用户 ID 的字符串形式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 错误码（如 30007 用户不存在、30014 超级管理员不可移除）。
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
        /// Initializes a new instance of the <see cref="DeleteUsersFailedItem" /> class.
        /// </summary>
        /// <param name="email">
        /// 删除失败的成员标识。通过 `emails` 指定成员时返回原始邮箱；通过 `user_ids` 指定成员且未找到成员时，返回用户 ID 的字符串形式。
        /// </param>
        /// <param name="code">
        /// 错误码（如 30007 用户不存在、30014 超级管理员不可移除）。
        /// </param>
        /// <param name="message">
        /// 失败原因。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteUsersFailedItem(
            string? email,
            int? code,
            string? message)
        {
            this.Email = email;
            this.Code = code;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUsersFailedItem" /> class.
        /// </summary>
        public DeleteUsersFailedItem()
        {
        }

    }
}