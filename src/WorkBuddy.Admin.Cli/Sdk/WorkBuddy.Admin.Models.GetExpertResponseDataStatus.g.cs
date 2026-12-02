
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: enabled
    /// </summary>
    public enum GetExpertResponseDataStatus
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetExpertResponseDataStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetExpertResponseDataStatus value)
        {
            return value switch
            {
                GetExpertResponseDataStatus.Disabled => "disabled",
                GetExpertResponseDataStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetExpertResponseDataStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetExpertResponseDataStatus.Disabled,
                "enabled" => GetExpertResponseDataStatus.Enabled,
                _ => null,
            };
        }
    }
}