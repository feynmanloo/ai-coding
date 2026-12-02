
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 来源：`purchased` 购买；`bonus` 运营赠送；`trial` 试用；`carryOver` 版本结转；`refund` 退款补偿发放（资源包来源，不是退款状态）；`dev` 开发用途；`sales` 销售用途；`unknown` 无法识别的来源。
    /// </summary>
    public enum UsageResourcePackageSource
    {
        /// <summary>
        ///
        /// </summary>
        Bonus,
        /// <summary>
        ///
        /// </summary>
        CarryOver,
        /// <summary>
        ///
        /// </summary>
        Dev,
        /// <summary>
        ///
        /// </summary>
        Purchased,
        /// <summary>
        ///
        /// </summary>
        Refund,
        /// <summary>
        ///
        /// </summary>
        Sales,
        /// <summary>
        ///
        /// </summary>
        Trial,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageResourcePackageSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageResourcePackageSource value)
        {
            return value switch
            {
                UsageResourcePackageSource.Bonus => "bonus",
                UsageResourcePackageSource.CarryOver => "carryOver",
                UsageResourcePackageSource.Dev => "dev",
                UsageResourcePackageSource.Purchased => "purchased",
                UsageResourcePackageSource.Refund => "refund",
                UsageResourcePackageSource.Sales => "sales",
                UsageResourcePackageSource.Trial => "trial",
                UsageResourcePackageSource.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageResourcePackageSource? ToEnum(string value)
        {
            return value switch
            {
                "bonus" => UsageResourcePackageSource.Bonus,
                "carryOver" => UsageResourcePackageSource.CarryOver,
                "dev" => UsageResourcePackageSource.Dev,
                "purchased" => UsageResourcePackageSource.Purchased,
                "refund" => UsageResourcePackageSource.Refund,
                "sales" => UsageResourcePackageSource.Sales,
                "trial" => UsageResourcePackageSource.Trial,
                "unknown" => UsageResourcePackageSource.Unknown,
                _ => null,
            };
        }
    }
}