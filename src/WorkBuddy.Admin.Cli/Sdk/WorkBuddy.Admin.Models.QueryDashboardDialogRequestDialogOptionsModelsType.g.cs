
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum QueryDashboardDialogRequestDialogOptionsModelsType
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
    public static class QueryDashboardDialogRequestDialogOptionsModelsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardDialogRequestDialogOptionsModelsType value)
        {
            return value switch
            {
                QueryDashboardDialogRequestDialogOptionsModelsType.All => "all",
                QueryDashboardDialogRequestDialogOptionsModelsType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardDialogRequestDialogOptionsModelsType? ToEnum(string value)
        {
            return value switch
            {
                "all" => QueryDashboardDialogRequestDialogOptionsModelsType.All,
                "selected" => QueryDashboardDialogRequestDialogOptionsModelsType.Selected,
                _ => null,
            };
        }
    }
}