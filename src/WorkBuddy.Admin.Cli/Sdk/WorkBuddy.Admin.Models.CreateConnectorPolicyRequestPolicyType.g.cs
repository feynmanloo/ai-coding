
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateConnectorPolicyRequestPolicyType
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
    public static class CreateConnectorPolicyRequestPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateConnectorPolicyRequestPolicyType value)
        {
            return value switch
            {
                CreateConnectorPolicyRequestPolicyType.Allow => "allow",
                CreateConnectorPolicyRequestPolicyType.Deny => "deny",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateConnectorPolicyRequestPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "allow" => CreateConnectorPolicyRequestPolicyType.Allow,
                "deny" => CreateConnectorPolicyRequestPolicyType.Deny,
                _ => null,
            };
        }
    }
}