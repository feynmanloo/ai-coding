
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListConnectorsStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Disabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListConnectorsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListConnectorsStatus value)
        {
            return value switch
            {
                ListConnectorsStatus.Active => "active",
                ListConnectorsStatus.Disabled => "disabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListConnectorsStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListConnectorsStatus.Active,
                "disabled" => ListConnectorsStatus.Disabled,
                _ => null,
            };
        }
    }
}