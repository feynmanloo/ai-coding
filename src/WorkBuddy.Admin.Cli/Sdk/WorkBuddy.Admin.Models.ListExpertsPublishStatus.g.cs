
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ListExpertsPublishStatus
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
    public static class ListExpertsPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExpertsPublishStatus value)
        {
            return value switch
            {
                ListExpertsPublishStatus.Draft => "draft",
                ListExpertsPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExpertsPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => ListExpertsPublishStatus.Draft,
                "published" => ListExpertsPublishStatus.Published,
                _ => null,
            };
        }
    }
}