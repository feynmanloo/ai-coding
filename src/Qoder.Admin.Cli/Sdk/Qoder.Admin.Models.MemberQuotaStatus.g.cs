
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 用户状态：`active`（正常）或 `restricted`（使用受限）。
    /// </summary>
    public enum MemberQuotaStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Restricted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MemberQuotaStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemberQuotaStatus value)
        {
            return value switch
            {
                MemberQuotaStatus.Active => "active",
                MemberQuotaStatus.Restricted => "restricted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemberQuotaStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => MemberQuotaStatus.Active,
                "restricted" => MemberQuotaStatus.Restricted,
                _ => null,
            };
        }
    }
}