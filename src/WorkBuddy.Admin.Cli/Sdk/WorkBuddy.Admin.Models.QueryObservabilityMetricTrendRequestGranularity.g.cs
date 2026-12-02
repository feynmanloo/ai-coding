
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 分桶粒度（非法值按 auto 处理）<br/>
    /// Default Value: auto<br/>
    /// Example: auto
    /// </summary>
    public enum QueryObservabilityMetricTrendRequestGranularity
    {
        /// <summary>
        ///
        /// </summary>
        x1d,
        /// <summary>
        ///
        /// </summary>
        x1h,
        /// <summary>
        ///
        /// </summary>
        x1m,
        /// <summary>
        ///
        /// </summary>
        x5m,
        /// <summary>
        ///
        /// </summary>
        Auto,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricTrendRequestGranularityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricTrendRequestGranularity value)
        {
            return value switch
            {
                QueryObservabilityMetricTrendRequestGranularity.x1d => "1d",
                QueryObservabilityMetricTrendRequestGranularity.x1h => "1h",
                QueryObservabilityMetricTrendRequestGranularity.x1m => "1m",
                QueryObservabilityMetricTrendRequestGranularity.x5m => "5m",
                QueryObservabilityMetricTrendRequestGranularity.Auto => "auto",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricTrendRequestGranularity? ToEnum(string value)
        {
            return value switch
            {
                "1d" => QueryObservabilityMetricTrendRequestGranularity.x1d,
                "1h" => QueryObservabilityMetricTrendRequestGranularity.x1h,
                "1m" => QueryObservabilityMetricTrendRequestGranularity.x1m,
                "5m" => QueryObservabilityMetricTrendRequestGranularity.x5m,
                "auto" => QueryObservabilityMetricTrendRequestGranularity.Auto,
                _ => null,
            };
        }
    }
}