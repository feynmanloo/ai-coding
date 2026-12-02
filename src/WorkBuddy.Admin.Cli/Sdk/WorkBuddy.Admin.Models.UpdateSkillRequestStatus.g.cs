
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 禁用时须同时传 disabledReason
    /// </summary>
    public enum UpdateSkillRequestStatus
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
    public static class UpdateSkillRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateSkillRequestStatus value)
        {
            return value switch
            {
                UpdateSkillRequestStatus.Disabled => "disabled",
                UpdateSkillRequestStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateSkillRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => UpdateSkillRequestStatus.Disabled,
                "enabled" => UpdateSkillRequestStatus.Enabled,
                _ => null,
            };
        }
    }
}