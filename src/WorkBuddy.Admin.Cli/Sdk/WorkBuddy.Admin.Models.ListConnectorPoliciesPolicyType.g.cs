
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListConnectorPoliciesPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
        /// <summary>
        ///
        /// </summary>
        Deny,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListConnectorPoliciesPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListConnectorPoliciesPolicyType value)
        {
            return value switch
            {
                ListConnectorPoliciesPolicyType.Allow => "allow",
                ListConnectorPoliciesPolicyType.Deny => "deny",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListConnectorPoliciesPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "allow" => ListConnectorPoliciesPolicyType.Allow,
                "deny" => ListConnectorPoliciesPolicyType.Deny,
                _ => null,
            };
        }
    }
}