
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: published
    /// </summary>
    public enum ListSkillsResponseDataItemPublishStatus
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
    public static class ListSkillsResponseDataItemPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSkillsResponseDataItemPublishStatus value)
        {
            return value switch
            {
                ListSkillsResponseDataItemPublishStatus.Draft => "draft",
                ListSkillsResponseDataItemPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSkillsResponseDataItemPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => ListSkillsResponseDataItemPublishStatus.Draft,
                "published" => ListSkillsResponseDataItemPublishStatus.Published,
                _ => null,
            };
        }
    }
}