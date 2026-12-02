
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType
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
    public static class QueryDashboardGenerationRequestGenerationOptionsLanguageFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType value)
        {
            return value switch
            {
                QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType.All => "all",
                QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType? ToEnum(string value)
        {
            return value switch
            {
                "all" => QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType.All,
                "selected" => QueryDashboardGenerationRequestGenerationOptionsLanguageFilterType.Selected,
                _ => null,
            };
        }
    }
}