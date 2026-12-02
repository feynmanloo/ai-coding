
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionsType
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
    public static class ListExtensionsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionsType value)
        {
            return value switch
            {
                ListExtensionsType.Connector => "connector",
                ListExtensionsType.Plugin => "plugin",
                ListExtensionsType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionsType? ToEnum(string value)
        {
            return value switch
            {
                "connector" => ListExtensionsType.Connector,
                "plugin" => ListExtensionsType.Plugin,
                "skill" => ListExtensionsType.Skill,
                _ => null,
            };
        }
    }
}