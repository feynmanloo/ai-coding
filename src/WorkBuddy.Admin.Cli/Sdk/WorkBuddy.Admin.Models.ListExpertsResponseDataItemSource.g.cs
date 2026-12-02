
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum ListExpertsResponseDataItemSource
    {
        /// <summary>
        ///
        /// </summary>
        Builtin,
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListExpertsResponseDataItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListExpertsResponseDataItemSource value)
        {
            return value switch
            {
                ListExpertsResponseDataItemSource.Builtin => "builtin",
                ListExpertsResponseDataItemSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListExpertsResponseDataItemSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListExpertsResponseDataItemSource.Builtin,
                "custom" => ListExpertsResponseDataItemSource.Custom,
                _ => null,
            };
        }
    }
}