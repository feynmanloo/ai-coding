
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: department
    /// </summary>
    public enum SetExpertVisibilityRequestScopeScopeType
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
    public static class SetExpertVisibilityRequestScopeScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetExpertVisibilityRequestScopeScopeType value)
        {
            return value switch
            {
                SetExpertVisibilityRequestScopeScopeType.Department => "department",
                SetExpertVisibilityRequestScopeScopeType.Group => "group",
                SetExpertVisibilityRequestScopeScopeType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetExpertVisibilityRequestScopeScopeType? ToEnum(string value)
        {
            return value switch
            {
                "department" => SetExpertVisibilityRequestScopeScopeType.Department,
                "group" => SetExpertVisibilityRequestScopeScopeType.Group,
                "user" => SetExpertVisibilityRequestScopeScopeType.User,
                _ => null,
            };
        }
    }
}