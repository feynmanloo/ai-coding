
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员的角色：`admin` 管理员；`member` 成员。不支持创建「超级管理员」角色。
    /// </summary>
    public enum AddUsersItemRole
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
    public static class AddUsersItemRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AddUsersItemRole value)
        {
            return value switch
            {
                AddUsersItemRole.Admin => "admin",
                AddUsersItemRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AddUsersItemRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => AddUsersItemRole.Admin,
                "member" => AddUsersItemRole.Member,
                _ => null,
            };
        }
    }
}