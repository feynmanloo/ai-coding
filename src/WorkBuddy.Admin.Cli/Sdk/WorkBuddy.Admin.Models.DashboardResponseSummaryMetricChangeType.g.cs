
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 变化类型<br/>
    /// Example: increase
    /// </summary>
    public enum DashboardResponseSummaryMetricChangeType
    {
        /// <summary>
        ///
        /// </summary>
        Decrease,
        /// <summary>
        ///
        /// </summary>
        Increase,
        /// <summary>
        ///
        /// </summary>
        New,
        /// <summary>
        ///
        /// </summary>
        Stable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DashboardResponseSummaryMetricChangeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DashboardResponseSummaryMetricChangeType value)
        {
            return value switch
            {
                DashboardResponseSummaryMetricChangeType.Decrease => "decrease",
                DashboardResponseSummaryMetricChangeType.Increase => "increase",
                DashboardResponseSummaryMetricChangeType.New => "new",
                DashboardResponseSummaryMetricChangeType.Stable => "stable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DashboardResponseSummaryMetricChangeType? ToEnum(string value)
        {
            return value switch
            {
                "decrease" => DashboardResponseSummaryMetricChangeType.Decrease,
                "increase" => DashboardResponseSummaryMetricChangeType.Increase,
                "new" => DashboardResponseSummaryMetricChangeType.New,
                "stable" => DashboardResponseSummaryMetricChangeType.Stable,
                _ => null,
            };
        }
    }
}