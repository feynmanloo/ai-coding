
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExtensionCollectionsProduct
    {
        /// <summary>
        ///
        /// </summary>
        Qoder,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListExtensionCollectionsProductExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExtensionCollectionsProduct value)
        {
            return value switch
            {
                ListExtensionCollectionsProduct.Qoder => "qoder",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExtensionCollectionsProduct? ToEnum(string value)
        {
            return value switch
            {
                "qoder" => ListExtensionCollectionsProduct.Qoder,
                _ => null,
            };
        }
    }
}