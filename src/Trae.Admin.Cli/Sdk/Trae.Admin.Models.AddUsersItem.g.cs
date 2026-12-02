
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddUsersItem
    {
        /// <summary>
        /// 成员的邮箱地址，须在同一企业内唯一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// 成员的名称。去除首尾空白后非空，最多 50 个 Unicode 字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserName { get; set; }

        /// <summary>
        /// 成员的角色：`admin` 管理员；`member` 成员。不支持创建「超级管理员」角色。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.AddUsersItemRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Trae.Admin.AddUsersItemRole Role { get; set; }

        /// <summary>
        /// 是否立即激活成员。`true`：立即激活为 `active` 状态；`false`：仅将成员信息添加至企业，状态为 `added`，不激活、不占用席位。<br/>
        /// 需为每个成员单独设置，同一请求中可混用两种值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activate_member")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ActivateMember { get; set; }

        /// <summary>
        /// 条件必填。成员账号的初始密码：长度至少 8 位；不能包含空白字符；大写字母、小写字母、数字、特殊字符四类中至少包含三类。<br/>
        /// `activate_member` 为 `true` 时必填；为 `false` 时必须省略，显式传入（包括空字符串）会导致该项失败。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        public string? Password { get; set; }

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
        /// Initializes a new instance of the <see cref="AddUsersItem" /> class.
        /// </summary>
        /// <param name="email">
        /// 成员的邮箱地址，须在同一企业内唯一。
        /// </param>
        /// <param name="userName">
        /// 成员的名称。去除首尾空白后非空，最多 50 个 Unicode 字符。
        /// </param>
        /// <param name="role">
        /// 成员的角色：`admin` 管理员；`member` 成员。不支持创建「超级管理员」角色。
        /// </param>
        /// <param name="activateMember">
        /// 是否立即激活成员。`true`：立即激活为 `active` 状态；`false`：仅将成员信息添加至企业，状态为 `added`，不激活、不占用席位。<br/>
        /// 需为每个成员单独设置，同一请求中可混用两种值。
        /// </param>
        /// <param name="password">
        /// 条件必填。成员账号的初始密码：长度至少 8 位；不能包含空白字符；大写字母、小写字母、数字、特殊字符四类中至少包含三类。<br/>
        /// `activate_member` 为 `true` 时必填；为 `false` 时必须省略，显式传入（包括空字符串）会导致该项失败。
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
        public AddUsersItem(
            string email,
            string userName,
            global::Trae.Admin.AddUsersItemRole role,
            bool activateMember,
            string? password,
            int? accountType,
            global::System.Collections.Generic.IList<string>? departmentIds)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.UserName = userName ?? throw new global::System.ArgumentNullException(nameof(userName));
            this.Role = role;
            this.ActivateMember = activateMember;
            this.Password = password;
            this.AccountType = accountType;
            this.DepartmentIds = departmentIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddUsersItem" /> class.
        /// </summary>
        public AddUsersItem()
        {
        }

    }
}