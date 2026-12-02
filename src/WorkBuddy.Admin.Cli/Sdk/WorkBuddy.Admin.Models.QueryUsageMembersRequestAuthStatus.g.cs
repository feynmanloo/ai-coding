
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 客户端授权状态筛选，可选。空串或不传表示全部（默认）； authorized 仅返回已授权成员，unauthorized 仅返回未授权成员。 授权状态严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。 过滤在分页之前执行：不满足条件的成员不会占用分页位置。 传入其它值返回 400。<br/>
    /// Example: unauthorized
    /// </summary>
    public enum QueryUsageMembersRequestAuthStatus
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
    public static class QueryUsageMembersRequestAuthStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryUsageMembersRequestAuthStatus value)
        {
            return value switch
            {
                QueryUsageMembersRequestAuthStatus.Authorized => "authorized",
                QueryUsageMembersRequestAuthStatus.Unauthorized => "unauthorized",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryUsageMembersRequestAuthStatus? ToEnum(string value)
        {
            return value switch
            {
                "authorized" => QueryUsageMembersRequestAuthStatus.Authorized,
                "unauthorized" => QueryUsageMembersRequestAuthStatus.Unauthorized,
                _ => null,
            };
        }
    }
}