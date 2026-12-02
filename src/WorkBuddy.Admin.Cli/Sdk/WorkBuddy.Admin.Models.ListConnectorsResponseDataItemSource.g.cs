
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListConnectorsResponseDataItemSource
    {
        /// <summary>
        ///
        /// </summary>
        Builtin,
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListConnectorsResponseDataItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListConnectorsResponseDataItemSource value)
        {
            return value switch
            {
                ListConnectorsResponseDataItemSource.Builtin => "builtin",
                ListConnectorsResponseDataItemSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListConnectorsResponseDataItemSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListConnectorsResponseDataItemSource.Builtin,
                "custom" => ListConnectorsResponseDataItemSource.Custom,
                _ => null,
            };
        }
    }
}