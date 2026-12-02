
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 账号状态：`active` 或 `archived`。
    /// </summary>
    public enum ServiceAccountStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Archived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountStatus value)
        {
            return value switch
            {
                ServiceAccountStatus.Active => "active",
                ServiceAccountStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ServiceAccountStatus.Active,
                "archived" => ServiceAccountStatus.Archived,
                _ => null,
            };
        }
    }
}