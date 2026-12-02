
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: ACCOUNT_EXISTS
    /// </summary>
    public enum AddOpenApiMembersResponseDataFailedListItemCode
    {
        /// <summary>
        ///
        /// </summary>
        AccountExists,
        /// <summary>
        ///
        /// </summary>
        AccountFailed,
        /// <summary>
        ///
        /// </summary>
        AccountInvalid,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AddOpenApiMembersResponseDataFailedListItemCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AddOpenApiMembersResponseDataFailedListItemCode value)
        {
            return value switch
            {
                AddOpenApiMembersResponseDataFailedListItemCode.AccountExists => "ACCOUNT_EXISTS",
                AddOpenApiMembersResponseDataFailedListItemCode.AccountFailed => "ACCOUNT_FAILED",
                AddOpenApiMembersResponseDataFailedListItemCode.AccountInvalid => "ACCOUNT_INVALID",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AddOpenApiMembersResponseDataFailedListItemCode? ToEnum(string value)
        {
            return value switch
            {
                "ACCOUNT_EXISTS" => AddOpenApiMembersResponseDataFailedListItemCode.AccountExists,
                "ACCOUNT_FAILED" => AddOpenApiMembersResponseDataFailedListItemCode.AccountFailed,
                "ACCOUNT_INVALID" => AddOpenApiMembersResponseDataFailedListItemCode.AccountInvalid,
                _ => null,
            };
        }
    }
}