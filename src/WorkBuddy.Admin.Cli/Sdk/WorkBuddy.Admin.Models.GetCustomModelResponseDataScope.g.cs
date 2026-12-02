
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum GetCustomModelResponseDataScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Specified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetCustomModelResponseDataScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCustomModelResponseDataScope value)
        {
            return value switch
            {
                GetCustomModelResponseDataScope.All => "all",
                GetCustomModelResponseDataScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCustomModelResponseDataScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetCustomModelResponseDataScope.All,
                "specified" => GetCustomModelResponseDataScope.Specified,
                _ => null,
            };
        }
    }
}