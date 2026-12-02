
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// Example: all
    /// </summary>
    public enum ClientFilterDataItemVersionsType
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
    public static class ClientFilterDataItemVersionsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClientFilterDataItemVersionsType value)
        {
            return value switch
            {
                ClientFilterDataItemVersionsType.All => "all",
                ClientFilterDataItemVersionsType.Selected => "selected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClientFilterDataItemVersionsType? ToEnum(string value)
        {
            return value switch
            {
                "all" => ClientFilterDataItemVersionsType.All,
                "selected" => ClientFilterDataItemVersionsType.Selected,
                _ => null,
            };
        }
    }
}