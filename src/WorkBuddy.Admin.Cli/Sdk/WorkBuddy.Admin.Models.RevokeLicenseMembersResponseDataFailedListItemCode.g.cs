
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: LICENSE_NOT_GRANTED
    /// </summary>
    public enum RevokeLicenseMembersResponseDataFailedListItemCode
    {
        /// <summary>
        ///
        /// </summary>
        LicenseNotGranted,
        /// <summary>
        ///
        /// </summary>
        ProtectedUser,
        /// <summary>
        ///
        /// </summary>
        RevokeFailed,
        /// <summary>
        ///
        /// </summary>
        UserNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RevokeLicenseMembersResponseDataFailedListItemCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RevokeLicenseMembersResponseDataFailedListItemCode value)
        {
            return value switch
            {
                RevokeLicenseMembersResponseDataFailedListItemCode.LicenseNotGranted => "LICENSE_NOT_GRANTED",
                RevokeLicenseMembersResponseDataFailedListItemCode.ProtectedUser => "PROTECTED_USER",
                RevokeLicenseMembersResponseDataFailedListItemCode.RevokeFailed => "REVOKE_FAILED",
                RevokeLicenseMembersResponseDataFailedListItemCode.UserNotFound => "USER_NOT_FOUND",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RevokeLicenseMembersResponseDataFailedListItemCode? ToEnum(string value)
        {
            return value switch
            {
                "LICENSE_NOT_GRANTED" => RevokeLicenseMembersResponseDataFailedListItemCode.LicenseNotGranted,
                "PROTECTED_USER" => RevokeLicenseMembersResponseDataFailedListItemCode.ProtectedUser,
                "REVOKE_FAILED" => RevokeLicenseMembersResponseDataFailedListItemCode.RevokeFailed,
                "USER_NOT_FOUND" => RevokeLicenseMembersResponseDataFailedListItemCode.UserNotFound,
                _ => null,
            };
        }
    }
}