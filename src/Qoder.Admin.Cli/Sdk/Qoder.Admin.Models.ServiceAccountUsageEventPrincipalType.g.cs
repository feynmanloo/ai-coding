
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 固定为 `serviceAccount`。
    /// </summary>
    public enum ServiceAccountUsageEventPrincipalType
    {
        /// <summary>
        ///
        /// </summary>
        ServiceAccount,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountUsageEventPrincipalTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountUsageEventPrincipalType value)
        {
            return value switch
            {
                ServiceAccountUsageEventPrincipalType.ServiceAccount => "serviceAccount",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountUsageEventPrincipalType? ToEnum(string value)
        {
            return value switch
            {
                "serviceAccount" => ServiceAccountUsageEventPrincipalType.ServiceAccount,
                _ => null,
            };
        }
    }
}