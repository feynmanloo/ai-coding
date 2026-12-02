
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum ListModelsSource
    {
        /// <summary>
        ///
        /// </summary>
        All,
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
    public static class ListModelsSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListModelsSource value)
        {
            return value switch
            {
                ListModelsSource.All => "all",
                ListModelsSource.Builtin => "builtin",
                ListModelsSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListModelsSource? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListModelsSource.All,
                "builtin" => ListModelsSource.Builtin,
                "custom" => ListModelsSource.Custom,
                _ => null,
            };
        }
    }
}