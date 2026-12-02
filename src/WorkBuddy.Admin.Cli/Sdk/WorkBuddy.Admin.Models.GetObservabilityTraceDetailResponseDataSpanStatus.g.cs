
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// span 状态<br/>
    /// Example: success
    /// </summary>
    public enum GetObservabilityTraceDetailResponseDataSpanStatus
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Partial,
        /// <summary>
        ///
        /// </summary>
        Success,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetObservabilityTraceDetailResponseDataSpanStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetObservabilityTraceDetailResponseDataSpanStatus value)
        {
            return value switch
            {
                GetObservabilityTraceDetailResponseDataSpanStatus.Failed => "failed",
                GetObservabilityTraceDetailResponseDataSpanStatus.Partial => "partial",
                GetObservabilityTraceDetailResponseDataSpanStatus.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetObservabilityTraceDetailResponseDataSpanStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => GetObservabilityTraceDetailResponseDataSpanStatus.Failed,
                "partial" => GetObservabilityTraceDetailResponseDataSpanStatus.Partial,
                "success" => GetObservabilityTraceDetailResponseDataSpanStatus.Success,
                _ => null,
            };
        }
    }
}