
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum SetSkillVisibilitySource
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
    public static class SetSkillVisibilitySourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetSkillVisibilitySource value)
        {
            return value switch
            {
                SetSkillVisibilitySource.Builtin => "builtin",
                SetSkillVisibilitySource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetSkillVisibilitySource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => SetSkillVisibilitySource.Builtin,
                "custom" => SetSkillVisibilitySource.Custom,
                _ => null,
            };
        }
    }
}