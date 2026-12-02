
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListConnectorsResponseDataItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Disabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListConnectorsResponseDataItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListConnectorsResponseDataItemStatus value)
        {
            return value switch
            {
                ListConnectorsResponseDataItemStatus.Active => "active",
                ListConnectorsResponseDataItemStatus.Disabled => "disabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListConnectorsResponseDataItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListConnectorsResponseDataItemStatus.Active,
                "disabled" => ListConnectorsResponseDataItemStatus.Disabled,
                _ => null,
            };
        }
    }
}