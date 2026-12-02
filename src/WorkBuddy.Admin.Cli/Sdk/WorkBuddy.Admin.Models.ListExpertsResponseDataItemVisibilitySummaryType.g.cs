
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum ListExpertsResponseDataItemVisibilitySummaryType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        ScopeList,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListExpertsResponseDataItemVisibilitySummaryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExpertsResponseDataItemVisibilitySummaryType value)
        {
            return value switch
            {
                ListExpertsResponseDataItemVisibilitySummaryType.All => "all",
                ListExpertsResponseDataItemVisibilitySummaryType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExpertsResponseDataItemVisibilitySummaryType? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListExpertsResponseDataItemVisibilitySummaryType.All,
                "scope_list" => ListExpertsResponseDataItemVisibilitySummaryType.ScopeList,
                _ => null,
            };
        }
    }
}