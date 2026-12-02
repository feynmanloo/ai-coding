
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum GetExpertVisibilityResponseDataType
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
    public static class GetExpertVisibilityResponseDataTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetExpertVisibilityResponseDataType value)
        {
            return value switch
            {
                GetExpertVisibilityResponseDataType.All => "all",
                GetExpertVisibilityResponseDataType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetExpertVisibilityResponseDataType? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetExpertVisibilityResponseDataType.All,
                "scope_list" => GetExpertVisibilityResponseDataType.ScopeList,
                _ => null,
            };
        }
    }
}