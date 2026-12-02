
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 操作者的信息。
    /// </summary>
    public sealed partial class AdminLogOperator
    {
        /// <summary>
        /// 操作者的 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// 操作者 ID 的字符串形式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id_str")]
        public string? UserIdStr { get; set; }

        /// <summary>
        /// 操作者的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 操作者的姓名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminLogOperator" /> class.
        /// </summary>
        /// <param name="userId">
        /// 操作者的 ID。
        /// </param>
        /// <param name="userIdStr">
        /// 操作者 ID 的字符串形式。
        /// </param>
        /// <param name="email">
        /// 操作者的邮箱。
        /// </param>
        /// <param name="name">
        /// 操作者的姓名。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AdminLogOperator(
            long? userId,
            string? userIdStr,
            string? email,
            string? name)
        {
            this.UserId = userId;
            this.UserIdStr = userIdStr;
            this.Email = email;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminLogOperator" /> class.
        /// </summary>
        public AdminLogOperator()
        {
        }

    }
}