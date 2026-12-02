
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 操作符<br/>
    /// Example: in
    /// </summary>
    public enum QueryObservabilityMetricTrendRequestFilterOp
    {
        /// <summary>
        ///
        /// </summary>
        Lte,
        /// <summary>
        ///
        /// </summary>
        Eq,
        /// <summary>
        ///
        /// </summary>
        Gte,
        /// <summary>
        ///
        /// </summary>
        In,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricTrendRequestFilterOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricTrendRequestFilterOp value)
        {
            return value switch
            {
                QueryObservabilityMetricTrendRequestFilterOp.Lte => "<=",
                QueryObservabilityMetricTrendRequestFilterOp.Eq => "=",
                QueryObservabilityMetricTrendRequestFilterOp.Gte => ">=",
                QueryObservabilityMetricTrendRequestFilterOp.In => "in",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricTrendRequestFilterOp? ToEnum(string value)
        {
            return value switch
            {
                "<=" => QueryObservabilityMetricTrendRequestFilterOp.Lte,
                "=" => QueryObservabilityMetricTrendRequestFilterOp.Eq,
                ">=" => QueryObservabilityMetricTrendRequestFilterOp.Gte,
                "in" => QueryObservabilityMetricTrendRequestFilterOp.In,
                _ => null,
            };
        }
    }
}