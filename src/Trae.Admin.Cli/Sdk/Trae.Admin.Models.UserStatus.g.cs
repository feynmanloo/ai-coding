
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员的状态：`active` 账号/席位使用中；`added` 已加入但未激活；`pending` 邀请中；<br/>
    /// `removed` 已移除（获取成员列表时仅在 `include_removed=true` 时返回）。
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Added,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Removed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserStatus value)
        {
            return value switch
            {
                UserStatus.Active => "active",
                UserStatus.Added => "added",
                UserStatus.Pending => "pending",
                UserStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UserStatus.Active,
                "added" => UserStatus.Added,
                "pending" => UserStatus.Pending,
                "removed" => UserStatus.Removed,
                _ => null,
            };
        }
    }
}