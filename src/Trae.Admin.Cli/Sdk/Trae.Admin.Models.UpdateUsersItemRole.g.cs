
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 条件必填（与 `user_name`、`department_ids` 至少传一个）。成员的新角色：`admin` 管理员；`member` 成员。<br/>
    /// 不支持设置为「超级管理员」；省略表示保留当前角色。
    /// </summary>
    public enum UpdateUsersItemRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Member,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateUsersItemRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUsersItemRole value)
        {
            return value switch
            {
                UpdateUsersItemRole.Admin => "admin",
                UpdateUsersItemRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUsersItemRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => UpdateUsersItemRole.Admin,
                "member" => UpdateUsersItemRole.Member,
                _ => null,
            };
        }
    }
}