
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// scope 非 none 时必填；scope=none 且省略时保留原策略。
    /// </summary>
    public enum UpdateExtensionDistributionRequestClientPolicy
    {
        /// <summary>
        ///
        /// </summary>
        Configurable,
        /// <summary>
        ///
        /// </summary>
        ForceEnabled,
        /// <summary>
        ///
        /// </summary>
        SilentEnabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateExtensionDistributionRequestClientPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateExtensionDistributionRequestClientPolicy value)
        {
            return value switch
            {
                UpdateExtensionDistributionRequestClientPolicy.Configurable => "configurable",
                UpdateExtensionDistributionRequestClientPolicy.ForceEnabled => "force_enabled",
                UpdateExtensionDistributionRequestClientPolicy.SilentEnabled => "silent_enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateExtensionDistributionRequestClientPolicy? ToEnum(string value)
        {
            return value switch
            {
                "configurable" => UpdateExtensionDistributionRequestClientPolicy.Configurable,
                "force_enabled" => UpdateExtensionDistributionRequestClientPolicy.ForceEnabled,
                "silent_enabled" => UpdateExtensionDistributionRequestClientPolicy.SilentEnabled,
                _ => null,
            };
        }
    }
}