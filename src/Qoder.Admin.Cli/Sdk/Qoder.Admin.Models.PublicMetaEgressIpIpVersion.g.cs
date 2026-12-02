
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 地址版本，由地址本身推导。
    /// </summary>
    public enum PublicMetaEgressIpIpVersion
    {
        /// <summary>
        ///
        /// </summary>
        IPv4,
        /// <summary>
        ///
        /// </summary>
        IPv6,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicMetaEgressIpIpVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicMetaEgressIpIpVersion value)
        {
            return value switch
            {
                PublicMetaEgressIpIpVersion.IPv4 => "IPv4",
                PublicMetaEgressIpIpVersion.IPv6 => "IPv6",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicMetaEgressIpIpVersion? ToEnum(string value)
        {
            return value switch
            {
                "IPv4" => PublicMetaEgressIpIpVersion.IPv4,
                "IPv6" => PublicMetaEgressIpIpVersion.IPv6,
                _ => null,
            };
        }
    }
}