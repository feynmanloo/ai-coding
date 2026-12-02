
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 主体类型：user=成员，app=应用<br/>
    /// Example: user
    /// </summary>
    public enum QueryUsageMemberDetailResponseDataItemPrincipalType
    {
        /// <summary>
        ///
        /// </summary>
        App,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryUsageMemberDetailResponseDataItemPrincipalTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryUsageMemberDetailResponseDataItemPrincipalType value)
        {
            return value switch
            {
                QueryUsageMemberDetailResponseDataItemPrincipalType.App => "app",
                QueryUsageMemberDetailResponseDataItemPrincipalType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryUsageMemberDetailResponseDataItemPrincipalType? ToEnum(string value)
        {
            return value switch
            {
                "app" => QueryUsageMemberDetailResponseDataItemPrincipalType.App,
                "user" => QueryUsageMemberDetailResponseDataItemPrincipalType.User,
                _ => null,
            };
        }
    }
}