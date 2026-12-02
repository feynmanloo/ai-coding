
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum ToggleSkillSource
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
    public static class ToggleSkillSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ToggleSkillSource value)
        {
            return value switch
            {
                ToggleSkillSource.Builtin => "builtin",
                ToggleSkillSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ToggleSkillSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ToggleSkillSource.Builtin,
                "custom" => ToggleSkillSource.Custom,
                _ => null,
            };
        }
    }
}