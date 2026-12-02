
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 批次状态：`active` 生效中；`exhausted` 已用尽；`expired` 已过期（后台异步刷新）；`refunded` 已退款作废。
    /// </summary>
    public enum UsageSeatMonthBatchStatus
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
    public static class UsageSeatMonthBatchStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageSeatMonthBatchStatus value)
        {
            return value switch
            {
                UsageSeatMonthBatchStatus.Active => "active",
                UsageSeatMonthBatchStatus.Exhausted => "exhausted",
                UsageSeatMonthBatchStatus.Expired => "expired",
                UsageSeatMonthBatchStatus.Refunded => "refunded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageSeatMonthBatchStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UsageSeatMonthBatchStatus.Active,
                "exhausted" => UsageSeatMonthBatchStatus.Exhausted,
                "expired" => UsageSeatMonthBatchStatus.Expired,
                "refunded" => UsageSeatMonthBatchStatus.Refunded,
                _ => null,
            };
        }
    }
}