
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 状态：`active` 生效中（仍需结合到期时间及其他消费条件判断）；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`unknown` 无法识别的状态。
    /// </summary>
    public enum UsageResourcePackageStatus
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
        Suspended,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageResourcePackageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageResourcePackageStatus value)
        {
            return value switch
            {
                UsageResourcePackageStatus.Active => "active",
                UsageResourcePackageStatus.Exhausted => "exhausted",
                UsageResourcePackageStatus.Expired => "expired",
                UsageResourcePackageStatus.Suspended => "suspended",
                UsageResourcePackageStatus.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageResourcePackageStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UsageResourcePackageStatus.Active,
                "exhausted" => UsageResourcePackageStatus.Exhausted,
                "expired" => UsageResourcePackageStatus.Expired,
                "suspended" => UsageResourcePackageStatus.Suspended,
                "unknown" => UsageResourcePackageStatus.Unknown,
                _ => null,
            };
        }
    }
}