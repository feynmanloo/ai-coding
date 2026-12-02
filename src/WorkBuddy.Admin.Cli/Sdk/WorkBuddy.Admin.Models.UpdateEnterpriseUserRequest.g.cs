
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateEnterpriseUserRequest
    {
        /// <summary>
        /// 企业内用户名称<br/>
        /// Example: 张三
        /// </summary>
        /// <example>张三</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userEnterpriseName")]
        public string? UserEnterpriseName { get; set; }

        /// <summary>
        /// 手机号，必须+86开头<br/>
        /// Example: +86138001380xxx
        /// </summary>
        /// <example>+86138001380xxx</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone")]
        public string? Phone { get; set; }

        /// <summary>
        /// 邮箱<br/>
        /// Example: &lt;EMAIL&gt;
        /// </summary>
        /// <example>&lt;EMAIL&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnterpriseUserRequest" /> class.
        /// </summary>
        /// <param name="userEnterpriseName">
        /// 企业内用户名称<br/>
        /// Example: 张三
        /// </param>
        /// <param name="phone">
        /// 手机号，必须+86开头<br/>
        /// Example: +86138001380xxx
        /// </param>
        /// <param name="email">
        /// 邮箱<br/>
        /// Example: &lt;EMAIL&gt;
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEnterpriseUserRequest(
            string? userEnterpriseName,
            string? phone,
            string? email)
        {
            this.UserEnterpriseName = userEnterpriseName;
            this.Phone = phone;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnterpriseUserRequest" /> class.
        /// </summary>
        public UpdateEnterpriseUserRequest()
        {
        }

    }
}