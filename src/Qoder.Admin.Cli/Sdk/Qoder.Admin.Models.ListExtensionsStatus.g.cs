
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionsStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Archived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListExtensionsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionsStatus value)
        {
            return value switch
            {
                ListExtensionsStatus.Active => "active",
                ListExtensionsStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionsStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListExtensionsStatus.Active,
                "archived" => ListExtensionsStatus.Archived,
                _ => null,
            };
        }
    }
}