
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: custom
    /// </summary>
    public enum GetModelResponseDataSource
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
    public static class GetModelResponseDataSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelResponseDataSource value)
        {
            return value switch
            {
                GetModelResponseDataSource.Builtin => "builtin",
                GetModelResponseDataSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelResponseDataSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => GetModelResponseDataSource.Builtin,
                "custom" => GetModelResponseDataSource.Custom,
                _ => null,
            };
        }
    }
}