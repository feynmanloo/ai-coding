
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 邮件邀请预分配角色。
    /// </summary>
    public enum EmailInvitationRole
    {
        /// <summary>
        ///
        /// </summary>
        OrgAdmin,
        /// <summary>
        ///
        /// </summary>
        OrgMember,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailInvitationRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailInvitationRole value)
        {
            return value switch
            {
                EmailInvitationRole.OrgAdmin => "org_admin",
                EmailInvitationRole.OrgMember => "org_member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailInvitationRole? ToEnum(string value)
        {
            return value switch
            {
                "org_admin" => EmailInvitationRole.OrgAdmin,
                "org_member" => EmailInvitationRole.OrgMember,
                _ => null,
            };
        }
    }
}