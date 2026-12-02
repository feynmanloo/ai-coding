
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 分组维度（缺省为单序列；不支持 department）<br/>
    /// Example: genai.response.model
    /// </summary>
    public enum QueryObservabilityMetricTrendRequestGroupBy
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
        GenaiRequestModel,
        /// <summary>
        ///
        /// </summary>
        GenaiResponseModel,
        /// <summary>
        ///
        /// </summary>
        TapmInstanceKey,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryObservabilityMetricTrendRequestGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricTrendRequestGroupBy value)
        {
            return value switch
            {
                QueryObservabilityMetricTrendRequestGroupBy.GenAiAgentName => "gen_ai.agent.name",
                QueryObservabilityMetricTrendRequestGroupBy.GenAiToolName => "gen_ai.tool.name",
                QueryObservabilityMetricTrendRequestGroupBy.GenaiRequestModel => "genai.request.model",
                QueryObservabilityMetricTrendRequestGroupBy.GenaiResponseModel => "genai.response.model",
                QueryObservabilityMetricTrendRequestGroupBy.TapmInstanceKey => "tapm.instance.key",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricTrendRequestGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "gen_ai.agent.name" => QueryObservabilityMetricTrendRequestGroupBy.GenAiAgentName,
                "gen_ai.tool.name" => QueryObservabilityMetricTrendRequestGroupBy.GenAiToolName,
                "genai.request.model" => QueryObservabilityMetricTrendRequestGroupBy.GenaiRequestModel,
                "genai.response.model" => QueryObservabilityMetricTrendRequestGroupBy.GenaiResponseModel,
                "tapm.instance.key" => QueryObservabilityMetricTrendRequestGroupBy.TapmInstanceKey,
                _ => null,
            };
        }
    }
}