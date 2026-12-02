
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionCollectionsVisibilityScope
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
    public static class ListExtensionCollectionsVisibilityScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionCollectionsVisibilityScope value)
        {
            return value switch
            {
                ListExtensionCollectionsVisibilityScope.All => "all",
                ListExtensionCollectionsVisibilityScope.Group => "group",
                ListExtensionCollectionsVisibilityScope.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionCollectionsVisibilityScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListExtensionCollectionsVisibilityScope.All,
                "group" => ListExtensionCollectionsVisibilityScope.Group,
                "none" => ListExtensionCollectionsVisibilityScope.None,
                _ => null,
            };
        }
    }
}