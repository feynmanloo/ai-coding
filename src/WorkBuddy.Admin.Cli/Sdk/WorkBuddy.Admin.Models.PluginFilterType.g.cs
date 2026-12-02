
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 筛选类型<br/>
    /// Example: all
    /// </summary>
    public enum PluginFilterType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Selected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginFilterType value)
        {
            return value switch
            {
                PluginFilterType.All => "all",
                PluginFilterType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginFilterType? ToEnum(string value)
        {
            return value switch
            {
                "all" => PluginFilterType.All,
                "selected" => PluginFilterType.Selected,
                _ => null,
            };
        }
    }
}