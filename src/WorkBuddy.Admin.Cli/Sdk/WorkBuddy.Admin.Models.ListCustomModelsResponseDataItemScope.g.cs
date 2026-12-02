
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 可见范围<br/>
    /// Example: all
    /// </summary>
    public enum ListCustomModelsResponseDataItemScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Specified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListCustomModelsResponseDataItemScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListCustomModelsResponseDataItemScope value)
        {
            return value switch
            {
                ListCustomModelsResponseDataItemScope.All => "all",
                ListCustomModelsResponseDataItemScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListCustomModelsResponseDataItemScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListCustomModelsResponseDataItemScope.All,
                "specified" => ListCustomModelsResponseDataItemScope.Specified,
                _ => null,
            };
        }
    }
}