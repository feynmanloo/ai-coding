
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListServiceAccountKeysStatus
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
    public static class ListServiceAccountKeysStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListServiceAccountKeysStatus value)
        {
            return value switch
            {
                ListServiceAccountKeysStatus.Active => "active",
                ListServiceAccountKeysStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListServiceAccountKeysStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListServiceAccountKeysStatus.Active,
                "revoked" => ListServiceAccountKeysStatus.Revoked,
                _ => null,
            };
        }
    }
}