
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListServiceAccountsStatus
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
    public static class ListServiceAccountsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListServiceAccountsStatus value)
        {
            return value switch
            {
                ListServiceAccountsStatus.Active => "active",
                ListServiceAccountsStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListServiceAccountsStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListServiceAccountsStatus.Active,
                "archived" => ListServiceAccountsStatus.Archived,
                _ => null,
            };
        }
    }
}