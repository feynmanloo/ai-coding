
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMemberUsageSummaryGroupBy
    {
        /// <summary>
        ///
        /// </summary>
        Operation,
        /// <summary>
        ///
        /// </summary>
        Source,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMemberUsageSummaryGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMemberUsageSummaryGroupBy value)
        {
            return value switch
            {
                GetMemberUsageSummaryGroupBy.Operation => "operation",
                GetMemberUsageSummaryGroupBy.Source => "source",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMemberUsageSummaryGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "operation" => GetMemberUsageSummaryGroupBy.Operation,
                "source" => GetMemberUsageSummaryGroupBy.Source,
                _ => null,
            };
        }
    }
}