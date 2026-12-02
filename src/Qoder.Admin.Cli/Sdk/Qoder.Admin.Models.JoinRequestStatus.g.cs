
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 加入申请状态。
    /// </summary>
    public enum JoinRequestStatus
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class JoinRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this JoinRequestStatus value)
        {
            return value switch
            {
                JoinRequestStatus.Approved => "APPROVED",
                JoinRequestStatus.Pending => "PENDING",
                JoinRequestStatus.Rejected => "REJECTED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static JoinRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "APPROVED" => JoinRequestStatus.Approved,
                "PENDING" => JoinRequestStatus.Pending,
                "REJECTED" => JoinRequestStatus.Rejected,
                _ => null,
            };
        }
    }
}