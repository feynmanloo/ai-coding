
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: scope_list
    /// </summary>
    public enum ListSkillsResponseDataItemVisibilitySummaryType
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
    public static class ListSkillsResponseDataItemVisibilitySummaryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSkillsResponseDataItemVisibilitySummaryType value)
        {
            return value switch
            {
                ListSkillsResponseDataItemVisibilitySummaryType.All => "all",
                ListSkillsResponseDataItemVisibilitySummaryType.ScopeList => "scope_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSkillsResponseDataItemVisibilitySummaryType? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListSkillsResponseDataItemVisibilitySummaryType.All,
                "scope_list" => ListSkillsResponseDataItemVisibilitySummaryType.ScopeList,
                _ => null,
            };
        }
    }
}