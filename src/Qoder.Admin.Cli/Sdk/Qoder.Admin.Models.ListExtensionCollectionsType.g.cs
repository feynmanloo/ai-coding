
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionCollectionsType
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
    public static class ListExtensionCollectionsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionCollectionsType value)
        {
            return value switch
            {
                ListExtensionCollectionsType.Connector => "connector",
                ListExtensionCollectionsType.Plugin => "plugin",
                ListExtensionCollectionsType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionCollectionsType? ToEnum(string value)
        {
            return value switch
            {
                "connector" => ListExtensionCollectionsType.Connector,
                "plugin" => ListExtensionCollectionsType.Plugin,
                "skill" => ListExtensionCollectionsType.Skill,
                _ => null,
            };
        }
    }
}