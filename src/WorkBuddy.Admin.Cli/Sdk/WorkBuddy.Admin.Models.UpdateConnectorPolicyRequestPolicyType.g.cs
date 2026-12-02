
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateConnectorPolicyRequestPolicyType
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
    public static class UpdateConnectorPolicyRequestPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateConnectorPolicyRequestPolicyType value)
        {
            return value switch
            {
                UpdateConnectorPolicyRequestPolicyType.Allow => "allow",
                UpdateConnectorPolicyRequestPolicyType.Deny => "deny",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateConnectorPolicyRequestPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "allow" => UpdateConnectorPolicyRequestPolicyType.Allow,
                "deny" => UpdateConnectorPolicyRequestPolicyType.Deny,
                _ => null,
            };
        }
    }
}