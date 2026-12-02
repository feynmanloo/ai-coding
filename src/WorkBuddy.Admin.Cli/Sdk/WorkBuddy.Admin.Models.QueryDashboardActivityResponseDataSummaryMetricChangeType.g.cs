
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 变化类型<br/>
    /// Example: increase
    /// </summary>
    public enum QueryDashboardActivityResponseDataSummaryMetricChangeType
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
    public static class QueryDashboardActivityResponseDataSummaryMetricChangeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardActivityResponseDataSummaryMetricChangeType value)
        {
            return value switch
            {
                QueryDashboardActivityResponseDataSummaryMetricChangeType.Decrease => "decrease",
                QueryDashboardActivityResponseDataSummaryMetricChangeType.Increase => "increase",
                QueryDashboardActivityResponseDataSummaryMetricChangeType.New => "new",
                QueryDashboardActivityResponseDataSummaryMetricChangeType.Stable => "stable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardActivityResponseDataSummaryMetricChangeType? ToEnum(string value)
        {
            return value switch
            {
                "decrease" => QueryDashboardActivityResponseDataSummaryMetricChangeType.Decrease,
                "increase" => QueryDashboardActivityResponseDataSummaryMetricChangeType.Increase,
                "new" => QueryDashboardActivityResponseDataSummaryMetricChangeType.New,
                "stable" => QueryDashboardActivityResponseDataSummaryMetricChangeType.Stable,
                _ => null,
            };
        }
    }
}