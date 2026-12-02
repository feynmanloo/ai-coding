
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 可见范围（全员 / 指定白名单）<br/>
    /// Example: all
    /// </summary>
    public enum ListBuiltinModelsResponseDataItemScope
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
    public static class ListBuiltinModelsResponseDataItemScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBuiltinModelsResponseDataItemScope value)
        {
            return value switch
            {
                ListBuiltinModelsResponseDataItemScope.All => "all",
                ListBuiltinModelsResponseDataItemScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBuiltinModelsResponseDataItemScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListBuiltinModelsResponseDataItemScope.All,
                "specified" => ListBuiltinModelsResponseDataItemScope.Specified,
                _ => null,
            };
        }
    }
}