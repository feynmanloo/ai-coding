
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateExpertRequestPublishStatus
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
    public static class UpdateExpertRequestPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateExpertRequestPublishStatus value)
        {
            return value switch
            {
                UpdateExpertRequestPublishStatus.Draft => "draft",
                UpdateExpertRequestPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateExpertRequestPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => UpdateExpertRequestPublishStatus.Draft,
                "published" => UpdateExpertRequestPublishStatus.Published,
                _ => null,
            };
        }
    }
}