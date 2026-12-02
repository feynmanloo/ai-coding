
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 周期切分模式，语义同「查询企业额度控制周期」接口；周期不可用时省略<br/>
    /// Example: default
    /// </summary>
    public enum GetUsageDefaultQuotaResponseDataCycleMode
    {
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        NaturalMonth,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetUsageDefaultQuotaResponseDataCycleModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetUsageDefaultQuotaResponseDataCycleMode value)
        {
            return value switch
            {
                GetUsageDefaultQuotaResponseDataCycleMode.Default => "default",
                GetUsageDefaultQuotaResponseDataCycleMode.NaturalMonth => "natural_month",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetUsageDefaultQuotaResponseDataCycleMode? ToEnum(string value)
        {
            return value switch
            {
                "default" => GetUsageDefaultQuotaResponseDataCycleMode.Default,
                "natural_month" => GetUsageDefaultQuotaResponseDataCycleMode.NaturalMonth,
                _ => null,
            };
        }
    }
}