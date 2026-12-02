
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum SetConnectorVisibilityRequestVisibilityType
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
    public static class SetConnectorVisibilityRequestVisibilityTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SetConnectorVisibilityRequestVisibilityType value)
        {
            return value switch
            {
                SetConnectorVisibilityRequestVisibilityType.All => "all",
                SetConnectorVisibilityRequestVisibilityType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SetConnectorVisibilityRequestVisibilityType? ToEnum(string value)
        {
            return value switch
            {
                "all" => SetConnectorVisibilityRequestVisibilityType.All,
                "scope_list" => SetConnectorVisibilityRequestVisibilityType.ScopeList,
                _ => null,
            };
        }
    }
}