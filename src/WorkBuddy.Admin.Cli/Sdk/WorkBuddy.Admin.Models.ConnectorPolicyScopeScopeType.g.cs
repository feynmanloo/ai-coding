
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ConnectorPolicyScopeScopeType
    {
        /// <summary>
        ///
        /// </summary>
        Department,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConnectorPolicyScopeScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConnectorPolicyScopeScopeType value)
        {
            return value switch
            {
                ConnectorPolicyScopeScopeType.Department => "department",
                ConnectorPolicyScopeScopeType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConnectorPolicyScopeScopeType? ToEnum(string value)
        {
            return value switch
            {
                "department" => ConnectorPolicyScopeScopeType.Department,
                "user" => ConnectorPolicyScopeScopeType.User,
                _ => null,
            };
        }
    }
}