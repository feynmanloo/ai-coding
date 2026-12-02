
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Default Value: all
    /// </summary>
    public enum ListConnectorsSource
    {
        /// <summary>
        ///
        /// </summary>
        All,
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
    public static class ListConnectorsSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListConnectorsSource value)
        {
            return value switch
            {
                ListConnectorsSource.All => "all",
                ListConnectorsSource.Builtin => "builtin",
                ListConnectorsSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListConnectorsSource? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListConnectorsSource.All,
                "builtin" => ListConnectorsSource.Builtin,
                "custom" => ListConnectorsSource.Custom,
                _ => null,
            };
        }
    }
}