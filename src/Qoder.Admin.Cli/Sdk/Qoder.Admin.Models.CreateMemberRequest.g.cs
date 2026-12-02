
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateMemberRequest
    {
        /// <summary>
        /// 新用户邮箱，邮箱域名必须已在组织中验证并启用。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// 用户和成员展示名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 初始密码，必须满足密码强度要求且不会在响应中返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Password { get; set; }

        /// <summary>
        /// 成员角色，可选 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MemberRoleJsonConverter))]
        public global::Qoder.Admin.MemberRole? Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMemberRequest" /> class.
        /// </summary>
        /// <param name="email">
        /// 新用户邮箱，邮箱域名必须已在组织中验证并启用。
        /// </param>
        /// <param name="name">
        /// 用户和成员展示名。
        /// </param>
        /// <param name="password">
        /// 初始密码，必须满足密码强度要求且不会在响应中返回。
        /// </param>
        /// <param name="role">
        /// 成员角色，可选 `org_member`、`org_admin`、`org_config_admin` 或 `org_directory`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateMemberRequest(
            string email,
            string name,
            string password,
            global::Qoder.Admin.MemberRole? role)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Password = password;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMemberRequest" /> class.
        /// </summary>
        public CreateMemberRequest()
        {
        }

    }
}