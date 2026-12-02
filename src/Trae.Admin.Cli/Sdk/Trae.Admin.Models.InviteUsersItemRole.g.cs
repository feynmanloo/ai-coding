
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 待邀请成员的角色：`admin` 管理员；`member` 成员。
    /// </summary>
    public enum InviteUsersItemRole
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
    public static class InviteUsersItemRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InviteUsersItemRole value)
        {
            return value switch
            {
                InviteUsersItemRole.Admin => "admin",
                InviteUsersItemRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InviteUsersItemRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => InviteUsersItemRole.Admin,
                "member" => InviteUsersItemRole.Member,
                _ => null,
            };
        }
    }
}