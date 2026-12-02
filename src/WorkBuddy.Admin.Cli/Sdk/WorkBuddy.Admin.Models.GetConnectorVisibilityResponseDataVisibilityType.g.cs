
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum GetConnectorVisibilityResponseDataVisibilityType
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
    public static class GetConnectorVisibilityResponseDataVisibilityTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetConnectorVisibilityResponseDataVisibilityType value)
        {
            return value switch
            {
                GetConnectorVisibilityResponseDataVisibilityType.All => "all",
                GetConnectorVisibilityResponseDataVisibilityType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetConnectorVisibilityResponseDataVisibilityType? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetConnectorVisibilityResponseDataVisibilityType.All,
                "scope_list" => GetConnectorVisibilityResponseDataVisibilityType.ScopeList,
                _ => null,
            };
        }
    }
}