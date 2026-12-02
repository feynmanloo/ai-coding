
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum QueryDashboardCompletionRequestCompletionOptionsModelsType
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
    public static class QueryDashboardCompletionRequestCompletionOptionsModelsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardCompletionRequestCompletionOptionsModelsType value)
        {
            return value switch
            {
                QueryDashboardCompletionRequestCompletionOptionsModelsType.All => "all",
                QueryDashboardCompletionRequestCompletionOptionsModelsType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardCompletionRequestCompletionOptionsModelsType? ToEnum(string value)
        {
            return value switch
            {
                "all" => QueryDashboardCompletionRequestCompletionOptionsModelsType.All,
                "selected" => QueryDashboardCompletionRequestCompletionOptionsModelsType.Selected,
                _ => null,
            };
        }
    }
}