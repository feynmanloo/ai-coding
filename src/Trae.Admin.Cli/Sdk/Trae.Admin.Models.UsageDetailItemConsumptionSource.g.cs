
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Token 或金额的消耗来源：<br/>
    /// - `basic`：基础会话额度<br/>
    /// - `pay_go`：按量计费（包含加量包）<br/>
    /// - `mixed`：基础会话额度和按量计费混合消耗<br/>
    /// - `enterprise_builtin`：企业自定义模型
    /// </summary>
    public enum UsageDetailItemConsumptionSource
    {
        /// <summary>
        ///
        /// </summary>
        Basic,
        /// <summary>
        ///
        /// </summary>
        EnterpriseBuiltin,
        /// <summary>
        ///
        /// </summary>
        Mixed,
        /// <summary>
        ///
        /// </summary>
        PayGo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageDetailItemConsumptionSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageDetailItemConsumptionSource value)
        {
            return value switch
            {
                UsageDetailItemConsumptionSource.Basic => "basic",
                UsageDetailItemConsumptionSource.EnterpriseBuiltin => "enterprise_builtin",
                UsageDetailItemConsumptionSource.Mixed => "mixed",
                UsageDetailItemConsumptionSource.PayGo => "pay_go",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageDetailItemConsumptionSource? ToEnum(string value)
        {
            return value switch
            {
                "basic" => UsageDetailItemConsumptionSource.Basic,
                "enterprise_builtin" => UsageDetailItemConsumptionSource.EnterpriseBuiltin,
                "mixed" => UsageDetailItemConsumptionSource.Mixed,
                "pay_go" => UsageDetailItemConsumptionSource.PayGo,
                _ => null,
            };
        }
    }
}