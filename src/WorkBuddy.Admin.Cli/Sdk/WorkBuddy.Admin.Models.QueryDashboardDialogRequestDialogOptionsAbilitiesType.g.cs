
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum QueryDashboardDialogRequestDialogOptionsAbilitiesType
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
    public static class QueryDashboardDialogRequestDialogOptionsAbilitiesTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardDialogRequestDialogOptionsAbilitiesType value)
        {
            return value switch
            {
                QueryDashboardDialogRequestDialogOptionsAbilitiesType.All => "all",
                QueryDashboardDialogRequestDialogOptionsAbilitiesType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardDialogRequestDialogOptionsAbilitiesType? ToEnum(string value)
        {
            return value switch
            {
                "all" => QueryDashboardDialogRequestDialogOptionsAbilitiesType.All,
                "selected" => QueryDashboardDialogRequestDialogOptionsAbilitiesType.Selected,
                _ => null,
            };
        }
    }
}