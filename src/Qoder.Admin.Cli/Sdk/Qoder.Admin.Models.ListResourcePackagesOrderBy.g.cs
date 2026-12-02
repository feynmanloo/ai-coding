
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Default Value: expiresAt
    /// </summary>
    public enum ListResourcePackagesOrderBy
    {
        /// <summary>
        ///
        /// </summary>
        ActivatedAt,
        /// <summary>
        ///
        /// </summary>
        ExpiresAt,
        /// <summary>
        ///
        /// </summary>
        RemainingValue,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListResourcePackagesOrderByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListResourcePackagesOrderBy value)
        {
            return value switch
            {
                ListResourcePackagesOrderBy.ActivatedAt => "activatedAt",
                ListResourcePackagesOrderBy.ExpiresAt => "expiresAt",
                ListResourcePackagesOrderBy.RemainingValue => "remainingValue",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListResourcePackagesOrderBy? ToEnum(string value)
        {
            return value switch
            {
                "activatedAt" => ListResourcePackagesOrderBy.ActivatedAt,
                "expiresAt" => ListResourcePackagesOrderBy.ExpiresAt,
                "remainingValue" => ListResourcePackagesOrderBy.RemainingValue,
                _ => null,
            };
        }
    }
}