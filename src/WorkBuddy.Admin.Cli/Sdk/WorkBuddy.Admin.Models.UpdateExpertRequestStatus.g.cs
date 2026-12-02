
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 禁用时须同时传 disabledReason
    /// </summary>
    public enum UpdateExpertRequestStatus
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
    public static class UpdateExpertRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateExpertRequestStatus value)
        {
            return value switch
            {
                UpdateExpertRequestStatus.Disabled => "disabled",
                UpdateExpertRequestStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateExpertRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => UpdateExpertRequestStatus.Disabled,
                "enabled" => UpdateExpertRequestStatus.Enabled,
                _ => null,
            };
        }
    }
}