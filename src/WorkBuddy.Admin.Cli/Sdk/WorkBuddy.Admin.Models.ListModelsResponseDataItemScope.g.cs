
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 作用范围（全员 / 指定白名单）<br/>
    /// Example: all
    /// </summary>
    public enum ListModelsResponseDataItemScope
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
    public static class ListModelsResponseDataItemScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListModelsResponseDataItemScope value)
        {
            return value switch
            {
                ListModelsResponseDataItemScope.All => "all",
                ListModelsResponseDataItemScope.Specified => "specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListModelsResponseDataItemScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListModelsResponseDataItemScope.All,
                "specified" => ListModelsResponseDataItemScope.Specified,
                _ => null,
            };
        }
    }
}