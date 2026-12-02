
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: enabled
    /// </summary>
    public enum GetSkillResponseDataStatus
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
    public static class GetSkillResponseDataStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSkillResponseDataStatus value)
        {
            return value switch
            {
                GetSkillResponseDataStatus.Disabled => "disabled",
                GetSkillResponseDataStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSkillResponseDataStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetSkillResponseDataStatus.Disabled,
                "enabled" => GetSkillResponseDataStatus.Enabled,
                _ => null,
            };
        }
    }
}