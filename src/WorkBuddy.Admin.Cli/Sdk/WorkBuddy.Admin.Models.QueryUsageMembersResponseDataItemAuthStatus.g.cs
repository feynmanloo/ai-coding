
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 客户端授权状态。每个成员的状态都是确定的，恒返回 authorized（已授权）或 unauthorized（未授权），不会为空串 （空串仅作为请求侧「全部」的入参语义）。 严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。<br/>
    /// Example: authorized
    /// </summary>
    public enum QueryUsageMembersResponseDataItemAuthStatus
    {
        /// <summary>
        ///
        /// </summary>
        Authorized,
        /// <summary>
        ///
        /// </summary>
        Unauthorized,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryUsageMembersResponseDataItemAuthStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryUsageMembersResponseDataItemAuthStatus value)
        {
            return value switch
            {
                QueryUsageMembersResponseDataItemAuthStatus.Authorized => "authorized",
                QueryUsageMembersResponseDataItemAuthStatus.Unauthorized => "unauthorized",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryUsageMembersResponseDataItemAuthStatus? ToEnum(string value)
        {
            return value switch
            {
                "authorized" => QueryUsageMembersResponseDataItemAuthStatus.Authorized,
                "unauthorized" => QueryUsageMembersResponseDataItemAuthStatus.Unauthorized,
                _ => null,
            };
        }
    }
}