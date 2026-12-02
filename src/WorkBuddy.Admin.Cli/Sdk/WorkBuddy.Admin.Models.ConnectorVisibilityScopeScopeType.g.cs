
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ConnectorVisibilityScopeScopeType
    {
        /// <summary>
        ///
        /// </summary>
        Department,
        /// <summary>
        ///
        /// </summary>
        Group,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConnectorVisibilityScopeScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConnectorVisibilityScopeScopeType value)
        {
            return value switch
            {
                ConnectorVisibilityScopeScopeType.Department => "department",
                ConnectorVisibilityScopeScopeType.Group => "group",
                ConnectorVisibilityScopeScopeType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConnectorVisibilityScopeScopeType? ToEnum(string value)
        {
            return value switch
            {
                "department" => ConnectorVisibilityScopeScopeType.Department,
                "group" => ConnectorVisibilityScopeScopeType.Group,
                "user" => ConnectorVisibilityScopeScopeType.User,
                _ => null,
            };
        }
    }
}