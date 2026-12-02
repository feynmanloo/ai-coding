
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum ListExpertsSource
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
    public static class ListExpertsSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExpertsSource value)
        {
            return value switch
            {
                ListExpertsSource.Builtin => "builtin",
                ListExpertsSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExpertsSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListExpertsSource.Builtin,
                "custom" => ListExpertsSource.Custom,
                _ => null,
            };
        }
    }
}