
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum GetModelResponseDataScope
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
    public static class GetModelResponseDataScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelResponseDataScope value)
        {
            return value switch
            {
                GetModelResponseDataScope.All => "all",
                GetModelResponseDataScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelResponseDataScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetModelResponseDataScope.All,
                "specified" => GetModelResponseDataScope.Specified,
                _ => null,
            };
        }
    }
}