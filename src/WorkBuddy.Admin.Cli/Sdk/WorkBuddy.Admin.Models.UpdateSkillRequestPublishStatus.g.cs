
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateSkillRequestPublishStatus
    {
        /// <summary>
        ///
        /// </summary>
        Draft,
        /// <summary>
        ///
        /// </summary>
        Published,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateSkillRequestPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateSkillRequestPublishStatus value)
        {
            return value switch
            {
                UpdateSkillRequestPublishStatus.Draft => "draft",
                UpdateSkillRequestPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateSkillRequestPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => UpdateSkillRequestPublishStatus.Draft,
                "published" => UpdateSkillRequestPublishStatus.Published,
                _ => null,
            };
        }
    }
}