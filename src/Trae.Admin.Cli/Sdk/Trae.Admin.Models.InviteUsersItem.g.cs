
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InviteUsersItem
    {
        /// <summary>
        /// 待邀请成员的邮箱地址，须在同一企业内唯一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// 待邀请成员的角色：`admin` 管理员；`member` 成员。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.InviteUsersItemRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Trae.Admin.InviteUsersItemRole Role { get; set; }

        /// <summary>
        /// 成员的名称。系统不会自动生成成员名称，省略不会导致邀请失败（可能返回 `user_name_missing` 警告）。<br/>
        /// 传入时去除首尾空白后不能为空，最多 50 个 Unicode 字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_name")]
        public string? UserName { get; set; }

        /// <summary>
        /// 为成员分配的账号类型：`1` 全端账号；`2` Work 专属账号。旧旗舰版套餐仅支持全端账号。<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 成员直属部门的 ID，至多 1 个。省略、传入 `null` 或 `[]` 时，成员会被分配到企业根部门。<br/>
        /// 部门 ID 可通过「获取单个父部门的子部门」或「按关键词搜索部门」接口获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_ids")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersItem" /> class.
        /// </summary>
        /// <param name="email">
        /// 待邀请成员的邮箱地址，须在同一企业内唯一。
        /// </param>
        /// <param name="role">
        /// 待邀请成员的角色：`admin` 管理员；`member` 成员。
        /// </param>
        /// <param name="userName">
        /// 成员的名称。系统不会自动生成成员名称，省略不会导致邀请失败（可能返回 `user_name_missing` 警告）。<br/>
        /// 传入时去除首尾空白后不能为空，最多 50 个 Unicode 字符。
        /// </param>
        /// <param name="accountType">
        /// 为成员分配的账号类型：`1` 全端账号；`2` Work 专属账号。旧旗舰版套餐仅支持全端账号。<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="departmentIds">
        /// 成员直属部门的 ID，至多 1 个。省略、传入 `null` 或 `[]` 时，成员会被分配到企业根部门。<br/>
        /// 部门 ID 可通过「获取单个父部门的子部门」或「按关键词搜索部门」接口获取。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InviteUsersItem(
            string email,
            global::Trae.Admin.InviteUsersItemRole role,
            string? userName,
            int? accountType,
            global::System.Collections.Generic.IList<string>? departmentIds)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.Role = role;
            this.UserName = userName;
            this.AccountType = accountType;
            this.DepartmentIds = departmentIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersItem" /> class.
        /// </summary>
        public InviteUsersItem()
        {
        }

    }
}