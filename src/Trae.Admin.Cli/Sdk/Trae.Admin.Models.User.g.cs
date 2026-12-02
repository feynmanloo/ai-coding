
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 企业成员信息。
    /// </summary>
    public sealed partial class User
    {
        /// <summary>
        /// 成员的 ID。大整数可能在部分语言中丢失精度，建议使用 `user_id_str`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// 成员 ID 的字符串形式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id_str")]
        public string? UserIdStr { get; set; }

        /// <summary>
        /// 成员的名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_name")]
        public string? UserName { get; set; }

        /// <summary>
        /// 成员的邮箱（系统内保存的规范邮箱）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的角色：`super_admin` 超级管理员；`admin` 管理员；`member` 成员。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UserRoleJsonConverter))]
        public global::Trae.Admin.UserRole? Role { get; set; }

        /// <summary>
        /// 成员的状态：`active` 账号/席位使用中；`added` 已加入但未激活；`pending` 邀请中；<br/>
        /// `removed` 已移除（获取成员列表时仅在 `include_removed=true` 时返回）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UserStatusJsonConverter))]
        public global::Trae.Admin.UserStatus? Status { get; set; }

        /// <summary>
        /// 成员加入企业的时间，Unix 毫秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("join_time")]
        public long? JoinTime { get; set; }

        /// <summary>
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。旧旗舰版套餐仅支持全端账号。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 成员直属部门信息列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departments")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UserDepartment>? Departments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="User" /> class.
        /// </summary>
        /// <param name="userId">
        /// 成员的 ID。大整数可能在部分语言中丢失精度，建议使用 `user_id_str`。
        /// </param>
        /// <param name="userIdStr">
        /// 成员 ID 的字符串形式。
        /// </param>
        /// <param name="userName">
        /// 成员的名称。
        /// </param>
        /// <param name="email">
        /// 成员的邮箱（系统内保存的规范邮箱）。
        /// </param>
        /// <param name="role">
        /// 成员的角色：`super_admin` 超级管理员；`admin` 管理员；`member` 成员。
        /// </param>
        /// <param name="status">
        /// 成员的状态：`active` 账号/席位使用中；`added` 已加入但未激活；`pending` 邀请中；<br/>
        /// `removed` 已移除（获取成员列表时仅在 `include_removed=true` 时返回）。
        /// </param>
        /// <param name="joinTime">
        /// 成员加入企业的时间，Unix 毫秒时间戳。
        /// </param>
        /// <param name="accountType">
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。旧旗舰版套餐仅支持全端账号。
        /// </param>
        /// <param name="departments">
        /// 成员直属部门信息列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public User(
            long? userId,
            string? userIdStr,
            string? userName,
            string? email,
            global::Trae.Admin.UserRole? role,
            global::Trae.Admin.UserStatus? status,
            long? joinTime,
            int? accountType,
            global::System.Collections.Generic.IList<global::Trae.Admin.UserDepartment>? departments)
        {
            this.UserId = userId;
            this.UserIdStr = userIdStr;
            this.UserName = userName;
            this.Email = email;
            this.Role = role;
            this.Status = status;
            this.JoinTime = joinTime;
            this.AccountType = accountType;
            this.Departments = departments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="User" /> class.
        /// </summary>
        public User()
        {
        }

    }
}