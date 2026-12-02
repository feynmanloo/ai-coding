
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 可分配的成员角色：`org_member`（组织成员）、`org_admin`（组织管理员）、`org_config_admin`（Config Admin）、`org_directory`（Directory）。
    /// </summary>
    public enum MemberRole
    {
        /// <summary>
        ///
        /// </summary>
        OrgAdmin,
        /// <summary>
        ///
        /// </summary>
        OrgConfigAdmin,
        /// <summary>
        ///
        /// </summary>
        OrgDirectory,
        /// <summary>
        ///
        /// </summary>
        OrgMember,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MemberRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemberRole value)
        {
            return value switch
            {
                MemberRole.OrgAdmin => "org_admin",
                MemberRole.OrgConfigAdmin => "org_config_admin",
                MemberRole.OrgDirectory => "org_directory",
                MemberRole.OrgMember => "org_member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemberRole? ToEnum(string value)
        {
            return value switch
            {
                "org_admin" => MemberRole.OrgAdmin,
                "org_config_admin" => MemberRole.OrgConfigAdmin,
                "org_directory" => MemberRole.OrgDirectory,
                "org_member" => MemberRole.OrgMember,
                _ => null,
            };
        }
    }
}