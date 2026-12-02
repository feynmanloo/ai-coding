
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 定位参数 `user_id`、`email` 至少传一个；待更新参数 `user_name`、`role`、`department_ids` 至少传一个。
    /// </summary>
    public sealed partial class UpdateUsersItem
    {
        /// <summary>
        /// 条件必填（与 `email` 至少传一个）。待更新成员的 ID。若与 `email` 同时传入，两者必须指向同一成员，否则该项失败（30114）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 条件必填（与 `user_id` 至少传一个）。待更新成员的邮箱地址。传入值去除首尾空白后按不区分大小写的方式精确匹配，不支持模糊搜索。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 条件必填（与 `role`、`department_ids` 至少传一个）。成员的新名称，去除首尾空白后不能为空，最多 50 个 Unicode 字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_name")]
        public string? UserName { get; set; }

        /// <summary>
        /// 条件必填（与 `user_name`、`department_ids` 至少传一个）。成员的新角色：`admin` 管理员；`member` 成员。<br/>
        /// 不支持设置为「超级管理员」；省略表示保留当前角色。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UpdateUsersItemRoleJsonConverter))]
        public global::Trae.Admin.UpdateUsersItemRole? Role { get; set; }

        /// <summary>
        /// 条件必填（与 `user_name`、`role` 至少传一个）。成员新直属部门的 ID，至多 1 个。<br/>
        /// 省略或传 `null` 表示不修改直属部门；传 `[]` 表示将该成员添加到企业根部门。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_ids")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// 条件必填（与 `email` 至少传一个）。待更新成员的 ID。若与 `email` 同时传入，两者必须指向同一成员，否则该项失败（30114）。
        /// </param>
        /// <param name="email">
        /// 条件必填（与 `user_id` 至少传一个）。待更新成员的邮箱地址。传入值去除首尾空白后按不区分大小写的方式精确匹配，不支持模糊搜索。
        /// </param>
        /// <param name="userName">
        /// 条件必填（与 `role`、`department_ids` 至少传一个）。成员的新名称，去除首尾空白后不能为空，最多 50 个 Unicode 字符。
        /// </param>
        /// <param name="role">
        /// 条件必填（与 `user_name`、`department_ids` 至少传一个）。成员的新角色：`admin` 管理员；`member` 成员。<br/>
        /// 不支持设置为「超级管理员」；省略表示保留当前角色。
        /// </param>
        /// <param name="departmentIds">
        /// 条件必填（与 `user_name`、`role` 至少传一个）。成员新直属部门的 ID，至多 1 个。<br/>
        /// 省略或传 `null` 表示不修改直属部门；传 `[]` 表示将该成员添加到企业根部门。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsersItem(
            string? userId,
            string? email,
            string? userName,
            global::Trae.Admin.UpdateUsersItemRole? role,
            global::System.Collections.Generic.IList<string>? departmentIds)
        {
            this.UserId = userId;
            this.Email = email;
            this.UserName = userName;
            this.Role = role;
            this.DepartmentIds = departmentIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersItem" /> class.
        /// </summary>
        public UpdateUsersItem()
        {
        }

    }
}