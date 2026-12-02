
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// `active` 或 `revoked`。
    /// </summary>
    public enum ServiceAccountKeyStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Revoked,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountKeyStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountKeyStatus value)
        {
            return value switch
            {
                ServiceAccountKeyStatus.Active => "active",
                ServiceAccountKeyStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountKeyStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ServiceAccountKeyStatus.Active,
                "revoked" => ServiceAccountKeyStatus.Revoked,
                _ => null,
            };
        }
    }
}