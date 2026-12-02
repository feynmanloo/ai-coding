
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListSkillsPublishStatus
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
    public static class ListSkillsPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSkillsPublishStatus value)
        {
            return value switch
            {
                ListSkillsPublishStatus.Draft => "draft",
                ListSkillsPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSkillsPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => ListSkillsPublishStatus.Draft,
                "published" => ListSkillsPublishStatus.Published,
                _ => null,
            };
        }
    }
}