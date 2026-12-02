
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: published
    /// </summary>
    public enum GetExpertResponseDataPublishStatus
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
    public static class GetExpertResponseDataPublishStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetExpertResponseDataPublishStatus value)
        {
            return value switch
            {
                GetExpertResponseDataPublishStatus.Draft => "draft",
                GetExpertResponseDataPublishStatus.Published => "published",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetExpertResponseDataPublishStatus? ToEnum(string value)
        {
            return value switch
            {
                "draft" => GetExpertResponseDataPublishStatus.Draft,
                "published" => GetExpertResponseDataPublishStatus.Published,
                _ => null,
            };
        }
    }
}