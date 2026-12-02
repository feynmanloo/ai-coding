
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 集合类型；创建后不可修改。
    /// </summary>
    public enum MarketExtensionCollectionType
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
    public static class MarketExtensionCollectionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketExtensionCollectionType value)
        {
            return value switch
            {
                MarketExtensionCollectionType.Connector => "connector",
                MarketExtensionCollectionType.Plugin => "plugin",
                MarketExtensionCollectionType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketExtensionCollectionType? ToEnum(string value)
        {
            return value switch
            {
                "connector" => MarketExtensionCollectionType.Connector,
                "plugin" => MarketExtensionCollectionType.Plugin,
                "skill" => MarketExtensionCollectionType.Skill,
                _ => null,
            };
        }
    }
}