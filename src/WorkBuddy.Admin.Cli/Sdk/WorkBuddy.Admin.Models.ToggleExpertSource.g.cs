
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum ToggleExpertSource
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
    public static class ToggleExpertSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ToggleExpertSource value)
        {
            return value switch
            {
                ToggleExpertSource.Builtin => "builtin",
                ToggleExpertSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ToggleExpertSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ToggleExpertSource.Builtin,
                "custom" => ToggleExpertSource.Custom,
                _ => null,
            };
        }
    }
}