
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 视图类型<br/>
    /// Example: metrics
    /// </summary>
    public enum QueryDashboardActivityRequestViewType
    {
        /// <summary>
        ///
        /// </summary>
        Metrics,
        /// <summary>
        ///
        /// </summary>
        Trends,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryDashboardActivityRequestViewTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardActivityRequestViewType value)
        {
            return value switch
            {
                QueryDashboardActivityRequestViewType.Metrics => "metrics",
                QueryDashboardActivityRequestViewType.Trends => "trends",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardActivityRequestViewType? ToEnum(string value)
        {
            return value switch
            {
                "metrics" => QueryDashboardActivityRequestViewType.Metrics,
                "trends" => QueryDashboardActivityRequestViewType.Trends,
                _ => null,
            };
        }
    }
}