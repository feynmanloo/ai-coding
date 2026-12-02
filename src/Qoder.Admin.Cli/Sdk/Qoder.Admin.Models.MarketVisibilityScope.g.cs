
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// none：全员不可见；all：全员可见；group：指定群组可见。
    /// </summary>
    public enum MarketVisibilityScope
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
    public static class MarketVisibilityScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketVisibilityScope value)
        {
            return value switch
            {
                MarketVisibilityScope.All => "all",
                MarketVisibilityScope.Group => "group",
                MarketVisibilityScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketVisibilityScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => MarketVisibilityScope.All,
                "group" => MarketVisibilityScope.Group,
                "none" => MarketVisibilityScope.None,
                _ => null,
            };
        }
    }
}