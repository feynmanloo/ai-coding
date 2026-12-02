
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionsContain
    {
        /// <summary>
        ///
        /// </summary>
        Agents,
        /// <summary>
        ///
        /// </summary>
        Commands,
        /// <summary>
        ///
        /// </summary>
        Hooks,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        Rules,
        /// <summary>
        ///
        /// </summary>
        Skills,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListExtensionsContainExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionsContain value)
        {
            return value switch
            {
                ListExtensionsContain.Agents => "agents",
                ListExtensionsContain.Commands => "commands",
                ListExtensionsContain.Hooks => "hooks",
                ListExtensionsContain.Mcp => "mcp",
                ListExtensionsContain.Rules => "rules",
                ListExtensionsContain.Skills => "skills",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionsContain? ToEnum(string value)
        {
            return value switch
            {
                "agents" => ListExtensionsContain.Agents,
                "commands" => ListExtensionsContain.Commands,
                "hooks" => ListExtensionsContain.Hooks,
                "mcp" => ListExtensionsContain.Mcp,
                "rules" => ListExtensionsContain.Rules,
                "skills" => ListExtensionsContain.Skills,
                _ => null,
            };
        }
    }
}