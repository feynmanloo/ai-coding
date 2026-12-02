
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionsScope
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
    public static class ListExtensionsScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionsScope value)
        {
            return value switch
            {
                ListExtensionsScope.All => "all",
                ListExtensionsScope.Group => "group",
                ListExtensionsScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionsScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListExtensionsScope.All,
                "group" => ListExtensionsScope.Group,
                "none" => ListExtensionsScope.None,
                _ => null,
            };
        }
    }
}