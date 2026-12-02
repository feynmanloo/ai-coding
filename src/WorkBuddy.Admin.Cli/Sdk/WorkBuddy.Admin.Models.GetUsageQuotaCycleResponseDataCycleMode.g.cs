
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 周期切分模式。default=按订阅生效日切片，natural_month=自然月切片<br/>
    /// Example: default
    /// </summary>
    public enum GetUsageQuotaCycleResponseDataCycleMode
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
    public static class GetUsageQuotaCycleResponseDataCycleModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetUsageQuotaCycleResponseDataCycleMode value)
        {
            return value switch
            {
                GetUsageQuotaCycleResponseDataCycleMode.Default => "default",
                GetUsageQuotaCycleResponseDataCycleMode.NaturalMonth => "natural_month",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetUsageQuotaCycleResponseDataCycleMode? ToEnum(string value)
        {
            return value switch
            {
                "default" => GetUsageQuotaCycleResponseDataCycleMode.Default,
                "natural_month" => GetUsageQuotaCycleResponseDataCycleMode.NaturalMonth,
                _ => null,
            };
        }
    }
}