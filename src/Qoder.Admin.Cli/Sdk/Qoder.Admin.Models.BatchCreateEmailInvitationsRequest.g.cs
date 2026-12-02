
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchCreateEmailInvitationsRequest
    {
        /// <summary>
        /// 每批 1 至 3000 个邮箱。去除首尾空白并转为小写；空字符串被忽略，处理后为空则报错。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Emails { get; set; }

        /// <summary>
        /// `org_member` 或 `org_admin`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.EmailInvitationRoleJsonConverter))]
        public global::Qoder.Admin.EmailInvitationRole? Role { get; set; }

        /// <summary>
        /// 邀请人的用户 UUID，须为本组织有效管理员（`org_admin` 或 `org_config_admin`），使用成员的 `userId`。省略时使用组织创建者；创建者信息缺失或不符合管理员资格时须显式提供。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inviterId")]
        public string? InviterId { get; set; }

        /// <summary>
        /// 有效期小时数，24 至 720；省略或超出该范围的 int32 值使用 168（7 天）；小数或超出 int32 范围的值会使请求体解析失败。<br/>
        /// Default Value: 168
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresInHours")]
        public int? ExpiresInHours { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateEmailInvitationsRequest" /> class.
        /// </summary>
        /// <param name="emails">
        /// 每批 1 至 3000 个邮箱。去除首尾空白并转为小写；空字符串被忽略，处理后为空则报错。
        /// </param>
        /// <param name="role">
        /// `org_member` 或 `org_admin`，默认 `org_member`。<br/>
        /// Default Value: org_member
        /// </param>
        /// <param name="inviterId">
        /// 邀请人的用户 UUID，须为本组织有效管理员（`org_admin` 或 `org_config_admin`），使用成员的 `userId`。省略时使用组织创建者；创建者信息缺失或不符合管理员资格时须显式提供。
        /// </param>
        /// <param name="expiresInHours">
        /// 有效期小时数，24 至 720；省略或超出该范围的 int32 值使用 168（7 天）；小数或超出 int32 范围的值会使请求体解析失败。<br/>
        /// Default Value: 168
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateEmailInvitationsRequest(
            global::System.Collections.Generic.IList<string> emails,
            global::Qoder.Admin.EmailInvitationRole? role,
            string? inviterId,
            int? expiresInHours)
        {
            this.Emails = emails ?? throw new global::System.ArgumentNullException(nameof(emails));
            this.Role = role;
            this.InviterId = inviterId;
            this.ExpiresInHours = expiresInHours;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateEmailInvitationsRequest" /> class.
        /// </summary>
        public BatchCreateEmailInvitationsRequest()
        {
        }

    }
}