
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: published
    /// </summary>
    public enum ListExpertsResponseDataItemPublishStatus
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
    public static class ListExpertsResponseDataItemPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExpertsResponseDataItemPublishStatus value)
        {
            return value switch
            {
                ListExpertsResponseDataItemPublishStatus.Draft => "draft",
                ListExpertsResponseDataItemPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExpertsResponseDataItemPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => ListExpertsResponseDataItemPublishStatus.Draft,
                "published" => ListExpertsResponseDataItemPublishStatus.Published,
                _ => null,
            };
        }
    }
}