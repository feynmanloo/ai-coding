
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 下发范围。
    /// </summary>
    public enum UpdateExtensionDistributionRequestScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Group,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateExtensionDistributionRequestScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateExtensionDistributionRequestScope value)
        {
            return value switch
            {
                UpdateExtensionDistributionRequestScope.All => "all",
                UpdateExtensionDistributionRequestScope.Group => "group",
                UpdateExtensionDistributionRequestScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateExtensionDistributionRequestScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => UpdateExtensionDistributionRequestScope.All,
                "group" => UpdateExtensionDistributionRequestScope.Group,
                "none" => UpdateExtensionDistributionRequestScope.None,
                _ => null,
            };
        }
    }
}