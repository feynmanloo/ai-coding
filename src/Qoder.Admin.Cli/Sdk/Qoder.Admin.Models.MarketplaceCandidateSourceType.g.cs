
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 公共内容类型。
    /// </summary>
    public enum MarketplaceCandidateSourceType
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
    public static class MarketplaceCandidateSourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketplaceCandidateSourceType value)
        {
            return value switch
            {
                MarketplaceCandidateSourceType.QoderPlugin => "qoder_plugin",
                MarketplaceCandidateSourceType.QoderSkill => "qoder_skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketplaceCandidateSourceType? ToEnum(string value)
        {
            return value switch
            {
                "qoder_plugin" => MarketplaceCandidateSourceType.QoderPlugin,
                "qoder_skill" => MarketplaceCandidateSourceType.QoderSkill,
                _ => null,
            };
        }
    }
}