
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 模型来源<br/>
    /// Example: custom
    /// </summary>
    public enum ListModelsResponseDataItemSource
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
    public static class ListModelsResponseDataItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListModelsResponseDataItemSource value)
        {
            return value switch
            {
                ListModelsResponseDataItemSource.Builtin => "builtin",
                ListModelsResponseDataItemSource.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListModelsResponseDataItemSource? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListModelsResponseDataItemSource.Builtin,
                "custom" => ListModelsResponseDataItemSource.Custom,
                _ => null,
            };
        }
    }
}