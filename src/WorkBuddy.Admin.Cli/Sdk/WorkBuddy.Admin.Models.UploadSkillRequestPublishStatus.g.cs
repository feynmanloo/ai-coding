
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 缺省 published<br/>
    /// Example: draft
    /// </summary>
    public enum UploadSkillRequestPublishStatus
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
    public static class UploadSkillRequestPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadSkillRequestPublishStatus value)
        {
            return value switch
            {
                UploadSkillRequestPublishStatus.Draft => "draft",
                UploadSkillRequestPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadSkillRequestPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => UploadSkillRequestPublishStatus.Draft,
                "published" => UploadSkillRequestPublishStatus.Published,
                _ => null,
            };
        }
    }
}