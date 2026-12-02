
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListServiceAccountResourcePackagesStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Exhausted,
        /// <summary>
        ///
        /// </summary>
        Expired,
        /// <summary>
        ///
        /// </summary>
        Refunded,
        /// <summary>
        ///
        /// </summary>
        Suspended,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListServiceAccountResourcePackagesStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListServiceAccountResourcePackagesStatus value)
        {
            return value switch
            {
                ListServiceAccountResourcePackagesStatus.Active => "active",
                ListServiceAccountResourcePackagesStatus.Exhausted => "exhausted",
                ListServiceAccountResourcePackagesStatus.Expired => "expired",
                ListServiceAccountResourcePackagesStatus.Refunded => "refunded",
                ListServiceAccountResourcePackagesStatus.Suspended => "suspended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListServiceAccountResourcePackagesStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListServiceAccountResourcePackagesStatus.Active,
                "exhausted" => ListServiceAccountResourcePackagesStatus.Exhausted,
                "expired" => ListServiceAccountResourcePackagesStatus.Expired,
                "refunded" => ListServiceAccountResourcePackagesStatus.Refunded,
                "suspended" => ListServiceAccountResourcePackagesStatus.Suspended,
                _ => null,
            };
        }
    }
}