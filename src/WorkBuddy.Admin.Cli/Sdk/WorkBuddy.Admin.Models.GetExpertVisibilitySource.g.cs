
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum GetExpertVisibilitySource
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
    public static class GetExpertVisibilitySourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetExpertVisibilitySource value)
        {
            return value switch
            {
                GetExpertVisibilitySource.Builtin => "builtin",
                GetExpertVisibilitySource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetExpertVisibilitySource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => GetExpertVisibilitySource.Builtin,
                "custom" => GetExpertVisibilitySource.Custom,
                _ => null,
            };
        }
    }
}