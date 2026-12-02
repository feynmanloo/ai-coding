
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 图表类型<br/>
    /// Example: pie
    /// </summary>
    public enum DashboardResponseChartsChartType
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
    public static class DashboardResponseChartsChartTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DashboardResponseChartsChartType value)
        {
            return value switch
            {
                DashboardResponseChartsChartType.Area => "area",
                DashboardResponseChartsChartType.Bar => "bar",
                DashboardResponseChartsChartType.Donut => "donut",
                DashboardResponseChartsChartType.Line => "line",
                DashboardResponseChartsChartType.Pie => "pie",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DashboardResponseChartsChartType? ToEnum(string value)
        {
            return value switch
            {
                "area" => DashboardResponseChartsChartType.Area,
                "bar" => DashboardResponseChartsChartType.Bar,
                "donut" => DashboardResponseChartsChartType.Donut,
                "line" => DashboardResponseChartsChartType.Line,
                "pie" => DashboardResponseChartsChartType.Pie,
                _ => null,
            };
        }
    }
}