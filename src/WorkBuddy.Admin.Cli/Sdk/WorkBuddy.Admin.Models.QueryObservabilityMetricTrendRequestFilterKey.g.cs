
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 过滤键（不支持 user.id）<br/>
    /// Example: genai.response.model
    /// </summary>
    public enum QueryObservabilityMetricTrendRequestFilterKey
    {
        /// <summary>
        ///
        /// </summary>
        GenAiAgentName,
        /// <summary>
        ///
        /// </summary>
        GenAiToolName,
        /// <summary>
        ///
        /// </summary>
        GenaiResponseModel,
        /// <summary>
        ///
        /// </summary>
        MinStartTimeExpr,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricTrendRequestFilterKeyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricTrendRequestFilterKey value)
        {
            return value switch
            {
                QueryObservabilityMetricTrendRequestFilterKey.GenAiAgentName => "gen_ai.agent.name",
                QueryObservabilityMetricTrendRequestFilterKey.GenAiToolName => "gen_ai.tool.name",
                QueryObservabilityMetricTrendRequestFilterKey.GenaiResponseModel => "genai.response.model",
                QueryObservabilityMetricTrendRequestFilterKey.MinStartTimeExpr => "min_start_time_expr",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricTrendRequestFilterKey? ToEnum(string value)
        {
            return value switch
            {
                "gen_ai.agent.name" => QueryObservabilityMetricTrendRequestFilterKey.GenAiAgentName,
                "gen_ai.tool.name" => QueryObservabilityMetricTrendRequestFilterKey.GenAiToolName,
                "genai.response.model" => QueryObservabilityMetricTrendRequestFilterKey.GenaiResponseModel,
                "min_start_time_expr" => QueryObservabilityMetricTrendRequestFilterKey.MinStartTimeExpr,
                _ => null,
            };
        }
    }
}