
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListSeatMonthBatchesStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Exhausted,
        /// <summary>
        ///
        /// </summary>
        Expired,
        /// <summary>
        ///
        /// </summary>
        Refunded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSeatMonthBatchesStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSeatMonthBatchesStatus value)
        {
            return value switch
            {
                ListSeatMonthBatchesStatus.Active => "active",
                ListSeatMonthBatchesStatus.Exhausted => "exhausted",
                ListSeatMonthBatchesStatus.Expired => "expired",
                ListSeatMonthBatchesStatus.Refunded => "refunded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSeatMonthBatchesStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListSeatMonthBatchesStatus.Active,
                "exhausted" => ListSeatMonthBatchesStatus.Exhausted,
                "expired" => ListSeatMonthBatchesStatus.Expired,
                "refunded" => ListSeatMonthBatchesStatus.Refunded,
                _ => null,
            };
        }
    }
}