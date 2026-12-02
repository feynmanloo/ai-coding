
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 扣费金额的币种：<br/>
    /// - `CNY`：人民币<br/>
    /// - `USD`：美金
    /// </summary>
    public enum UsageCurrency
    {
        /// <summary>
        ///
        /// </summary>
        Cny,
        /// <summary>
        ///
        /// </summary>
        Usd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageCurrencyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageCurrency value)
        {
            return value switch
            {
                UsageCurrency.Cny => "CNY",
                UsageCurrency.Usd => "USD",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageCurrency? ToEnum(string value)
        {
            return value switch
            {
                "CNY" => UsageCurrency.Cny,
                "USD" => UsageCurrency.Usd,
                _ => null,
            };
        }
    }
}