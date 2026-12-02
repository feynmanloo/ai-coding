
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 排序方向<br/>
    /// Example: desc
    /// </summary>
    public enum QueryDashboardMemberDataRequestMemberOptionsSortOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryDashboardMemberDataRequestMemberOptionsSortOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryDashboardMemberDataRequestMemberOptionsSortOrder value)
        {
            return value switch
            {
                QueryDashboardMemberDataRequestMemberOptionsSortOrder.Asc => "asc",
                QueryDashboardMemberDataRequestMemberOptionsSortOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryDashboardMemberDataRequestMemberOptionsSortOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => QueryDashboardMemberDataRequestMemberOptionsSortOrder.Asc,
                "desc" => QueryDashboardMemberDataRequestMemberOptionsSortOrder.Desc,
                _ => null,
            };
        }
    }
}