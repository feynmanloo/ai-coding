
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Default Value: asc
    /// </summary>
    public enum ListResourcePackagesOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListResourcePackagesOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListResourcePackagesOrder value)
        {
            return value switch
            {
                ListResourcePackagesOrder.Asc => "asc",
                ListResourcePackagesOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListResourcePackagesOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => ListResourcePackagesOrder.Asc,
                "desc" => ListResourcePackagesOrder.Desc,
                _ => null,
            };
        }
    }
}