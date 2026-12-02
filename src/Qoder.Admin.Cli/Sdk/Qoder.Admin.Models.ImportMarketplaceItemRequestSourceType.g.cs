
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 公共内容类型。
    /// </summary>
    public enum ImportMarketplaceItemRequestSourceType
    {
        /// <summary>
        ///
        /// </summary>
        QoderPlugin,
        /// <summary>
        ///
        /// </summary>
        QoderSkill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImportMarketplaceItemRequestSourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImportMarketplaceItemRequestSourceType value)
        {
            return value switch
            {
                ImportMarketplaceItemRequestSourceType.QoderPlugin => "qoder_plugin",
                ImportMarketplaceItemRequestSourceType.QoderSkill => "qoder_skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImportMarketplaceItemRequestSourceType? ToEnum(string value)
        {
            return value switch
            {
                "qoder_plugin" => ImportMarketplaceItemRequestSourceType.QoderPlugin,
                "qoder_skill" => ImportMarketplaceItemRequestSourceType.QoderSkill,
                _ => null,
            };
        }
    }
}