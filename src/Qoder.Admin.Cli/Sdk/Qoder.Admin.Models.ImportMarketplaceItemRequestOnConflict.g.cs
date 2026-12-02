
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 冲突处理方式；reject（默认）或 overwrite。<br/>
    /// Default Value: reject
    /// </summary>
    public enum ImportMarketplaceItemRequestOnConflict
    {
        /// <summary>
        ///
        /// </summary>
        Overwrite,
        /// <summary>
        ///
        /// </summary>
        Reject,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImportMarketplaceItemRequestOnConflictExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImportMarketplaceItemRequestOnConflict value)
        {
            return value switch
            {
                ImportMarketplaceItemRequestOnConflict.Overwrite => "overwrite",
                ImportMarketplaceItemRequestOnConflict.Reject => "reject",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImportMarketplaceItemRequestOnConflict? ToEnum(string value)
        {
            return value switch
            {
                "overwrite" => ImportMarketplaceItemRequestOnConflict.Overwrite,
                "reject" => ImportMarketplaceItemRequestOnConflict.Reject,
                _ => null,
            };
        }
    }
}