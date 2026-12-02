
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 视图类型<br/>
    /// Example: metrics
    /// </summary>
    public enum QueryDashboardCompletionRequestViewType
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
    public static class QueryDashboardCompletionRequestViewTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardCompletionRequestViewType value)
        {
            return value switch
            {
                QueryDashboardCompletionRequestViewType.Metrics => "metrics",
                QueryDashboardCompletionRequestViewType.Trends => "trends",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardCompletionRequestViewType? ToEnum(string value)
        {
            return value switch
            {
                "metrics" => QueryDashboardCompletionRequestViewType.Metrics,
                "trends" => QueryDashboardCompletionRequestViewType.Trends,
                _ => null,
            };
        }
    }
}