
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 分组维度（缺省 = 整窗聚合）<br/>
    /// Example: genai.response.model
    /// </summary>
    public enum QueryObservabilityMetricRecordsRequestGroupBy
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
    public static class QueryObservabilityMetricRecordsRequestGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityMetricRecordsRequestGroupBy value)
        {
            return value switch
            {
                QueryObservabilityMetricRecordsRequestGroupBy.GenAiAgentName => "gen_ai.agent.name",
                QueryObservabilityMetricRecordsRequestGroupBy.GenAiToolName => "gen_ai.tool.name",
                QueryObservabilityMetricRecordsRequestGroupBy.GenaiRequestModel => "genai.request.model",
                QueryObservabilityMetricRecordsRequestGroupBy.GenaiResponseModel => "genai.response.model",
                QueryObservabilityMetricRecordsRequestGroupBy.TapmInstanceKey => "tapm.instance.key",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityMetricRecordsRequestGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "gen_ai.agent.name" => QueryObservabilityMetricRecordsRequestGroupBy.GenAiAgentName,
                "gen_ai.tool.name" => QueryObservabilityMetricRecordsRequestGroupBy.GenAiToolName,
                "genai.request.model" => QueryObservabilityMetricRecordsRequestGroupBy.GenaiRequestModel,
                "genai.response.model" => QueryObservabilityMetricRecordsRequestGroupBy.GenaiResponseModel,
                "tapm.instance.key" => QueryObservabilityMetricRecordsRequestGroupBy.TapmInstanceKey,
                _ => null,
            };
        }
    }
}