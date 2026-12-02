
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 视图类型<br/>
    /// Example: metrics
    /// </summary>
    public enum QueryDashboardDialogRequestViewType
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
    public static class QueryDashboardDialogRequestViewTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardDialogRequestViewType value)
        {
            return value switch
            {
                QueryDashboardDialogRequestViewType.Metrics => "metrics",
                QueryDashboardDialogRequestViewType.Trends => "trends",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardDialogRequestViewType? ToEnum(string value)
        {
            return value switch
            {
                "metrics" => QueryDashboardDialogRequestViewType.Metrics,
                "trends" => QueryDashboardDialogRequestViewType.Trends,
                _ => null,
            };
        }
    }
}