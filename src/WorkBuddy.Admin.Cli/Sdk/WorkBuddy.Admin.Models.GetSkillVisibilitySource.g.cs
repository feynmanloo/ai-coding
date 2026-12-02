
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum GetSkillVisibilitySource
    {
        /// <summary>
        ///
        /// </summary>
        Builtin,
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetSkillVisibilitySourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSkillVisibilitySource value)
        {
            return value switch
            {
                GetSkillVisibilitySource.Builtin => "builtin",
                GetSkillVisibilitySource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSkillVisibilitySource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => GetSkillVisibilitySource.Builtin,
                "custom" => GetSkillVisibilitySource.Custom,
                _ => null,
            };
        }
    }
}