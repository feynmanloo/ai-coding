
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Selected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryDashboardCompletionRequestCompletionOptionsLanguageFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType value)
        {
            return value switch
            {
                QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType.All => "all",
                QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType? ToEnum(string value)
        {
            return value switch
            {
                "all" => QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType.All,
                "selected" => QueryDashboardCompletionRequestCompletionOptionsLanguageFilterType.Selected,
                _ => null,
            };
        }
    }
}