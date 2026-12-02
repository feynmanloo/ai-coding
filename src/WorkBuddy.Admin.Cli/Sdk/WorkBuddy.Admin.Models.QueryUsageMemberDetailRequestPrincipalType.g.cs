
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryUsageMemberDetailRequestPrincipalType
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
    public static class QueryUsageMemberDetailRequestPrincipalTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryUsageMemberDetailRequestPrincipalType value)
        {
            return value switch
            {
                QueryUsageMemberDetailRequestPrincipalType.App => "app",
                QueryUsageMemberDetailRequestPrincipalType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryUsageMemberDetailRequestPrincipalType? ToEnum(string value)
        {
            return value switch
            {
                "app" => QueryUsageMemberDetailRequestPrincipalType.App,
                "user" => QueryUsageMemberDetailRequestPrincipalType.User,
                _ => null,
            };
        }
    }
}