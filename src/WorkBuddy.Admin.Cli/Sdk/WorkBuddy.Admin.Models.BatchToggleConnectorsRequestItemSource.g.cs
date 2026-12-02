
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchToggleConnectorsRequestItemSource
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
    public static class BatchToggleConnectorsRequestItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchToggleConnectorsRequestItemSource value)
        {
            return value switch
            {
                BatchToggleConnectorsRequestItemSource.Builtin => "builtin",
                BatchToggleConnectorsRequestItemSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchToggleConnectorsRequestItemSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => BatchToggleConnectorsRequestItemSource.Builtin,
                "custom" => BatchToggleConnectorsRequestItemSource.Custom,
                _ => null,
            };
        }
    }
}