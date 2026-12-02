
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ConnectorVisibilitySummaryType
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
    public static class ConnectorVisibilitySummaryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConnectorVisibilitySummaryType value)
        {
            return value switch
            {
                ConnectorVisibilitySummaryType.All => "all",
                ConnectorVisibilitySummaryType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConnectorVisibilitySummaryType? ToEnum(string value)
        {
            return value switch
            {
                "all" => ConnectorVisibilitySummaryType.All,
                "scope_list" => ConnectorVisibilitySummaryType.ScopeList,
                _ => null,
            };
        }
    }
}