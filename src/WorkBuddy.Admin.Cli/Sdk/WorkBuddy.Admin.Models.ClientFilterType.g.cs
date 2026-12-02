
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 筛选类型<br/>
    /// Example: all
    /// </summary>
    public enum ClientFilterType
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
    public static class ClientFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClientFilterType value)
        {
            return value switch
            {
                ClientFilterType.All => "all",
                ClientFilterType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClientFilterType? ToEnum(string value)
        {
            return value switch
            {
                "all" => ClientFilterType.All,
                "selected" => ClientFilterType.Selected,
                _ => null,
            };
        }
    }
}