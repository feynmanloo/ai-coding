
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 任务状态（兼容保留：数据源当前不返回对话状态，恒为 success）<br/>
    /// Example: success
    /// </summary>
    public enum QueryObservabilityTracesResponseDataRecordStatus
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
    public static class QueryObservabilityTracesResponseDataRecordStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryObservabilityTracesResponseDataRecordStatus value)
        {
            return value switch
            {
                QueryObservabilityTracesResponseDataRecordStatus.Failed => "failed",
                QueryObservabilityTracesResponseDataRecordStatus.Partial => "partial",
                QueryObservabilityTracesResponseDataRecordStatus.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryObservabilityTracesResponseDataRecordStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => QueryObservabilityTracesResponseDataRecordStatus.Failed,
                "partial" => QueryObservabilityTracesResponseDataRecordStatus.Partial,
                "success" => QueryObservabilityTracesResponseDataRecordStatus.Success,
                _ => null,
            };
        }
    }
}