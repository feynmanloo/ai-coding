
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 语义类型<br/>
    /// Example: input
    /// </summary>
    public enum GetObservabilityTraceDetailResponseDataSpanPayloadKind
    {
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Event,
        /// <summary>
        ///
        /// </summary>
        Input,
        /// <summary>
        ///
        /// </summary>
        Output,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetObservabilityTraceDetailResponseDataSpanPayloadKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetObservabilityTraceDetailResponseDataSpanPayloadKind value)
        {
            return value switch
            {
                GetObservabilityTraceDetailResponseDataSpanPayloadKind.Error => "error",
                GetObservabilityTraceDetailResponseDataSpanPayloadKind.Event => "event",
                GetObservabilityTraceDetailResponseDataSpanPayloadKind.Input => "input",
                GetObservabilityTraceDetailResponseDataSpanPayloadKind.Output => "output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetObservabilityTraceDetailResponseDataSpanPayloadKind? ToEnum(string value)
        {
            return value switch
            {
                "error" => GetObservabilityTraceDetailResponseDataSpanPayloadKind.Error,
                "event" => GetObservabilityTraceDetailResponseDataSpanPayloadKind.Event,
                "input" => GetObservabilityTraceDetailResponseDataSpanPayloadKind.Input,
                "output" => GetObservabilityTraceDetailResponseDataSpanPayloadKind.Output,
                _ => null,
            };
        }
    }
}