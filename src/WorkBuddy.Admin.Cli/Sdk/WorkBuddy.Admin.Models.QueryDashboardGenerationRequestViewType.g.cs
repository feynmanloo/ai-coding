
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 视图类型<br/>
    /// Example: metrics
    /// </summary>
    public enum QueryDashboardGenerationRequestViewType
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
    public static class QueryDashboardGenerationRequestViewTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardGenerationRequestViewType value)
        {
            return value switch
            {
                QueryDashboardGenerationRequestViewType.Metrics => "metrics",
                QueryDashboardGenerationRequestViewType.Trends => "trends",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardGenerationRequestViewType? ToEnum(string value)
        {
            return value switch
            {
                "metrics" => QueryDashboardGenerationRequestViewType.Metrics,
                "trends" => QueryDashboardGenerationRequestViewType.Trends,
                _ => null,
            };
        }
    }
}