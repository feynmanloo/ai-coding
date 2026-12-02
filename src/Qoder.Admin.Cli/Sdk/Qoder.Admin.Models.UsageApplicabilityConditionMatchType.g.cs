
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// `exact` 精确匹配或 `regex` 正则匹配；无法识别时为 `unknown`。
    /// </summary>
    public enum UsageApplicabilityConditionMatchType
    {
        /// <summary>
        ///
        /// </summary>
        Exact,
        /// <summary>
        ///
        /// </summary>
        Regex,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageApplicabilityConditionMatchTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageApplicabilityConditionMatchType value)
        {
            return value switch
            {
                UsageApplicabilityConditionMatchType.Exact => "exact",
                UsageApplicabilityConditionMatchType.Regex => "regex",
                UsageApplicabilityConditionMatchType.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageApplicabilityConditionMatchType? ToEnum(string value)
        {
            return value switch
            {
                "exact" => UsageApplicabilityConditionMatchType.Exact,
                "regex" => UsageApplicabilityConditionMatchType.Regex,
                "unknown" => UsageApplicabilityConditionMatchType.Unknown,
                _ => null,
            };
        }
    }
}