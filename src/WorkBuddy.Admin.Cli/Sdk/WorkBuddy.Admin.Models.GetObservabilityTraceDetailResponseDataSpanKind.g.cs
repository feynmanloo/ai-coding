
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// span 类型（无法判定时为空串）<br/>
    /// Example: llm
    /// </summary>
    public enum GetObservabilityTraceDetailResponseDataSpanKind
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Infra,
        /// <summary>
        ///
        /// </summary>
        Llm,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        Task,
        /// <summary>
        ///
        /// </summary>
        Tool,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetObservabilityTraceDetailResponseDataSpanKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetObservabilityTraceDetailResponseDataSpanKind value)
        {
            return value switch
            {
                GetObservabilityTraceDetailResponseDataSpanKind.Agent => "agent",
                GetObservabilityTraceDetailResponseDataSpanKind.Infra => "infra",
                GetObservabilityTraceDetailResponseDataSpanKind.Llm => "llm",
                GetObservabilityTraceDetailResponseDataSpanKind.System => "system",
                GetObservabilityTraceDetailResponseDataSpanKind.Task => "task",
                GetObservabilityTraceDetailResponseDataSpanKind.Tool => "tool",
                GetObservabilityTraceDetailResponseDataSpanKind.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetObservabilityTraceDetailResponseDataSpanKind? ToEnum(string value)
        {
            return value switch
            {
                "agent" => GetObservabilityTraceDetailResponseDataSpanKind.Agent,
                "infra" => GetObservabilityTraceDetailResponseDataSpanKind.Infra,
                "llm" => GetObservabilityTraceDetailResponseDataSpanKind.Llm,
                "system" => GetObservabilityTraceDetailResponseDataSpanKind.System,
                "task" => GetObservabilityTraceDetailResponseDataSpanKind.Task,
                "tool" => GetObservabilityTraceDetailResponseDataSpanKind.Tool,
                "user" => GetObservabilityTraceDetailResponseDataSpanKind.User,
                _ => null,
            };
        }
    }
}