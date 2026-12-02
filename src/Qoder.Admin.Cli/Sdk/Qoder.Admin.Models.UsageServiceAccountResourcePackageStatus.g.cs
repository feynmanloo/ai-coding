
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 状态：`active` 生效中；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`refunded` 已退款（停止后续消费，保留累计用量）；`unknown` 无法识别的状态。
    /// </summary>
    public enum UsageServiceAccountResourcePackageStatus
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
        /// <summary>
        ///
        /// </summary>
        Suspended,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageServiceAccountResourcePackageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageServiceAccountResourcePackageStatus value)
        {
            return value switch
            {
                UsageServiceAccountResourcePackageStatus.Active => "active",
                UsageServiceAccountResourcePackageStatus.Exhausted => "exhausted",
                UsageServiceAccountResourcePackageStatus.Expired => "expired",
                UsageServiceAccountResourcePackageStatus.Refunded => "refunded",
                UsageServiceAccountResourcePackageStatus.Suspended => "suspended",
                UsageServiceAccountResourcePackageStatus.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageServiceAccountResourcePackageStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UsageServiceAccountResourcePackageStatus.Active,
                "exhausted" => UsageServiceAccountResourcePackageStatus.Exhausted,
                "expired" => UsageServiceAccountResourcePackageStatus.Expired,
                "refunded" => UsageServiceAccountResourcePackageStatus.Refunded,
                "suspended" => UsageServiceAccountResourcePackageStatus.Suspended,
                "unknown" => UsageServiceAccountResourcePackageStatus.Unknown,
                _ => null,
            };
        }
    }
}