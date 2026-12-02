
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 图表类型<br/>
    /// Example: pie
    /// </summary>
    public enum QueryDashboardActivityResponseDataChartsChartType
    {
        /// <summary>
        ///
        /// </summary>
        Area,
        /// <summary>
        ///
        /// </summary>
        Bar,
        /// <summary>
        ///
        /// </summary>
        Donut,
        /// <summary>
        ///
        /// </summary>
        Line,
        /// <summary>
        ///
        /// </summary>
        Pie,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryDashboardActivityResponseDataChartsChartTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardActivityResponseDataChartsChartType value)
        {
            return value switch
            {
                QueryDashboardActivityResponseDataChartsChartType.Area => "area",
                QueryDashboardActivityResponseDataChartsChartType.Bar => "bar",
                QueryDashboardActivityResponseDataChartsChartType.Donut => "donut",
                QueryDashboardActivityResponseDataChartsChartType.Line => "line",
                QueryDashboardActivityResponseDataChartsChartType.Pie => "pie",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardActivityResponseDataChartsChartType? ToEnum(string value)
        {
            return value switch
            {
                "area" => QueryDashboardActivityResponseDataChartsChartType.Area,
                "bar" => QueryDashboardActivityResponseDataChartsChartType.Bar,
                "donut" => QueryDashboardActivityResponseDataChartsChartType.Donut,
                "line" => QueryDashboardActivityResponseDataChartsChartType.Line,
                "pie" => QueryDashboardActivityResponseDataChartsChartType.Pie,
                _ => null,
            };
        }
    }
}