
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 内容类型。
    /// </summary>
    public enum MarketExtensionType
    {
        /// <summary>
        ///
        /// </summary>
        Connector,
        /// <summary>
        ///
        /// </summary>
        Plugin,
        /// <summary>
        ///
        /// </summary>
        Skill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketExtensionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketExtensionType value)
        {
            return value switch
            {
                MarketExtensionType.Connector => "connector",
                MarketExtensionType.Plugin => "plugin",
                MarketExtensionType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketExtensionType? ToEnum(string value)
        {
            return value switch
            {
                "connector" => MarketExtensionType.Connector,
                "plugin" => MarketExtensionType.Plugin,
                "skill" => MarketExtensionType.Skill,
                _ => null,
            };
        }
    }
}