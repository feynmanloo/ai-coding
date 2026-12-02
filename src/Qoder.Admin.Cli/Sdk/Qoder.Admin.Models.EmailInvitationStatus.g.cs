
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 邮件邀请状态：`PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。
    /// </summary>
    public enum EmailInvitationStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Expired,
        /// <summary>
        ///
        /// </summary>
        Joined,
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailInvitationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailInvitationStatus value)
        {
            return value switch
            {
                EmailInvitationStatus.Cancelled => "CANCELLED",
                EmailInvitationStatus.Expired => "EXPIRED",
                EmailInvitationStatus.Joined => "JOINED",
                EmailInvitationStatus.Pending => "PENDING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailInvitationStatus? ToEnum(string value)
        {
            return value switch
            {
                "CANCELLED" => EmailInvitationStatus.Cancelled,
                "EXPIRED" => EmailInvitationStatus.Expired,
                "JOINED" => EmailInvitationStatus.Joined,
                "PENDING" => EmailInvitationStatus.Pending,
                _ => null,
            };
        }
    }
}