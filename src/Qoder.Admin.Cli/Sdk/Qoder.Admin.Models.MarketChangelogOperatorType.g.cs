
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// user 或 apiKey。
    /// </summary>
    public enum MarketChangelogOperatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketChangelogOperatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketChangelogOperatorType value)
        {
            return value switch
            {
                MarketChangelogOperatorType.ApiKey => "apiKey",
                MarketChangelogOperatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketChangelogOperatorType? ToEnum(string value)
        {
            return value switch
            {
                "apiKey" => MarketChangelogOperatorType.ApiKey,
                "user" => MarketChangelogOperatorType.User,
                _ => null,
            };
        }
    }
}