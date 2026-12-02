
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum GetSkillVisibilityResponseDataType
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
    public static class GetSkillVisibilityResponseDataTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSkillVisibilityResponseDataType value)
        {
            return value switch
            {
                GetSkillVisibilityResponseDataType.All => "all",
                GetSkillVisibilityResponseDataType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSkillVisibilityResponseDataType? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetSkillVisibilityResponseDataType.All,
                "scope_list" => GetSkillVisibilityResponseDataType.ScopeList,
                _ => null,
            };
        }
    }
}