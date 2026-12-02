
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 缺省 published<br/>
    /// Example: draft
    /// </summary>
    public enum UploadExpertRequestPublishStatus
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
    public static class UploadExpertRequestPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadExpertRequestPublishStatus value)
        {
            return value switch
            {
                UploadExpertRequestPublishStatus.Draft => "draft",
                UploadExpertRequestPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadExpertRequestPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => UploadExpertRequestPublishStatus.Draft,
                "published" => UploadExpertRequestPublishStatus.Published,
                _ => null,
            };
        }
    }
}