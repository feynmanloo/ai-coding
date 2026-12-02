
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员的角色：`super_admin` 超级管理员；`admin` 管理员；`member` 成员。
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Member,
        /// <summary>
        ///
        /// </summary>
        SuperAdmin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserRole value)
        {
            return value switch
            {
                UserRole.Admin => "admin",
                UserRole.Member => "member",
                UserRole.SuperAdmin => "super_admin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => UserRole.Admin,
                "member" => UserRole.Member,
                "super_admin" => UserRole.SuperAdmin,
                _ => null,
            };
        }
    }
}