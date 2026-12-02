
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ConnectorPolicySummaryPolicyType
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
    public static class ConnectorPolicySummaryPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConnectorPolicySummaryPolicyType value)
        {
            return value switch
            {
                ConnectorPolicySummaryPolicyType.Allow => "allow",
                ConnectorPolicySummaryPolicyType.Deny => "deny",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConnectorPolicySummaryPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "allow" => ConnectorPolicySummaryPolicyType.Allow,
                "deny" => ConnectorPolicySummaryPolicyType.Deny,
                _ => null,
            };
        }
    }
}