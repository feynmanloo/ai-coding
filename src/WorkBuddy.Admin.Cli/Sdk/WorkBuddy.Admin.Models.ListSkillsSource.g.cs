
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum ListSkillsSource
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
    public static class ListSkillsSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSkillsSource value)
        {
            return value switch
            {
                ListSkillsSource.Builtin => "builtin",
                ListSkillsSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSkillsSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListSkillsSource.Builtin,
                "custom" => ListSkillsSource.Custom,
                _ => null,
            };
        }
    }
}