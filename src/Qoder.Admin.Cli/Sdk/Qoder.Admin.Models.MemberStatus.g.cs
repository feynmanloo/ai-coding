
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员状态：`ENABLED`（正常）、`DISABLED`（已停用）、`UNACTIVATED`（未激活）、`APPROVE_PENDING`（待审批）、`APPROVE_DECLINED`（审批拒绝）、`DELETED`（已移除）。
    /// </summary>
    public enum MemberStatus
    {
        /// <summary>
        ///
        /// </summary>
        ApproveDeclined,
        /// <summary>
        ///
        /// </summary>
        ApprovePending,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
        /// <summary>
        ///
        /// </summary>
        Unactivated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MemberStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemberStatus value)
        {
            return value switch
            {
                MemberStatus.ApproveDeclined => "APPROVE_DECLINED",
                MemberStatus.ApprovePending => "APPROVE_PENDING",
                MemberStatus.Deleted => "DELETED",
                MemberStatus.Disabled => "DISABLED",
                MemberStatus.Enabled => "ENABLED",
                MemberStatus.Unactivated => "UNACTIVATED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemberStatus? ToEnum(string value)
        {
            return value switch
            {
                "APPROVE_DECLINED" => MemberStatus.ApproveDeclined,
                "APPROVE_PENDING" => MemberStatus.ApprovePending,
                "DELETED" => MemberStatus.Deleted,
                "DISABLED" => MemberStatus.Disabled,
                "ENABLED" => MemberStatus.Enabled,
                "UNACTIVATED" => MemberStatus.Unactivated,
                _ => null,
            };
        }
    }
}