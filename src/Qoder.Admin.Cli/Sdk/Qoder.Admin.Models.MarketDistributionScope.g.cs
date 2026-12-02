
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// none：不下发；all：全员；group：指定群组。
    /// </summary>
    public enum MarketDistributionScope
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
    public static class MarketDistributionScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketDistributionScope value)
        {
            return value switch
            {
                MarketDistributionScope.All => "all",
                MarketDistributionScope.Group => "group",
                MarketDistributionScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketDistributionScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => MarketDistributionScope.All,
                "group" => MarketDistributionScope.Group,
                "none" => MarketDistributionScope.None,
                _ => null,
            };
        }
    }
}