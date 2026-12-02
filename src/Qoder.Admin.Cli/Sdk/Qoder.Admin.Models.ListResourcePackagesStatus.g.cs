
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListResourcePackagesStatus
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
        Suspended,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListResourcePackagesStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListResourcePackagesStatus value)
        {
            return value switch
            {
                ListResourcePackagesStatus.Active => "active",
                ListResourcePackagesStatus.Exhausted => "exhausted",
                ListResourcePackagesStatus.Expired => "expired",
                ListResourcePackagesStatus.Suspended => "suspended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListResourcePackagesStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListResourcePackagesStatus.Active,
                "exhausted" => ListResourcePackagesStatus.Exhausted,
                "expired" => ListResourcePackagesStatus.Expired,
                "suspended" => ListResourcePackagesStatus.Suspended,
                _ => null,
            };
        }
    }
}