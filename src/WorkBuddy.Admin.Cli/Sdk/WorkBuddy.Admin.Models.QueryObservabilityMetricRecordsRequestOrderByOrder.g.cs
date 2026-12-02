
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 排序方向<br/>
    /// Default Value: desc<br/>
    /// Example: desc
    /// </summary>
    public enum QueryObservabilityMetricRecordsRequestOrderByOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricRecordsRequestOrderByOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricRecordsRequestOrderByOrder value)
        {
            return value switch
            {
                QueryObservabilityMetricRecordsRequestOrderByOrder.Asc => "asc",
                QueryObservabilityMetricRecordsRequestOrderByOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricRecordsRequestOrderByOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => QueryObservabilityMetricRecordsRequestOrderByOrder.Asc,
                "desc" => QueryObservabilityMetricRecordsRequestOrderByOrder.Desc,
                _ => null,
            };
        }
    }
}