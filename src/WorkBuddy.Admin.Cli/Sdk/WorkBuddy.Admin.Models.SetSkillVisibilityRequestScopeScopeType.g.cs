
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: department
    /// </summary>
    public enum SetSkillVisibilityRequestScopeScopeType
    {
        /// <summary>
        ///
        /// </summary>
        Department,
        /// <summary>
        ///
        /// </summary>
        Group,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SetSkillVisibilityRequestScopeScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetSkillVisibilityRequestScopeScopeType value)
        {
            return value switch
            {
                SetSkillVisibilityRequestScopeScopeType.Department => "department",
                SetSkillVisibilityRequestScopeScopeType.Group => "group",
                SetSkillVisibilityRequestScopeScopeType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetSkillVisibilityRequestScopeScopeType? ToEnum(string value)
        {
            return value switch
            {
                "department" => SetSkillVisibilityRequestScopeScopeType.Department,
                "group" => SetSkillVisibilityRequestScopeScopeType.Group,
                "user" => SetSkillVisibilityRequestScopeScopeType.User,
                _ => null,
            };
        }
    }
}