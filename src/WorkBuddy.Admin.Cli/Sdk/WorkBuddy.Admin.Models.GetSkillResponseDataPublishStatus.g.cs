
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: published
    /// </summary>
    public enum GetSkillResponseDataPublishStatus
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
    public static class GetSkillResponseDataPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSkillResponseDataPublishStatus value)
        {
            return value switch
            {
                GetSkillResponseDataPublishStatus.Draft => "draft",
                GetSkillResponseDataPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSkillResponseDataPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => GetSkillResponseDataPublishStatus.Draft,
                "published" => GetSkillResponseDataPublishStatus.Published,
                _ => null,
            };
        }
    }
}