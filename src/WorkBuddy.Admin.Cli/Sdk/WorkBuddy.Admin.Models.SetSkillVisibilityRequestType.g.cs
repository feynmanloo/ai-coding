
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum SetSkillVisibilityRequestType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        ScopeList,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SetSkillVisibilityRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetSkillVisibilityRequestType value)
        {
            return value switch
            {
                SetSkillVisibilityRequestType.All => "all",
                SetSkillVisibilityRequestType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetSkillVisibilityRequestType? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetSkillVisibilityRequestType.All,
                "scope_list" => SetSkillVisibilityRequestType.ScopeList,
                _ => null,
            };
        }
    }
}