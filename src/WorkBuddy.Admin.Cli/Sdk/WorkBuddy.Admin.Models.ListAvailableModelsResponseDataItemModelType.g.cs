
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 模型类型<br/>
    /// Example: builtin
    /// </summary>
    public enum ListAvailableModelsResponseDataItemModelType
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
    public static class ListAvailableModelsResponseDataItemModelTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListAvailableModelsResponseDataItemModelType value)
        {
            return value switch
            {
                ListAvailableModelsResponseDataItemModelType.Builtin => "builtin",
                ListAvailableModelsResponseDataItemModelType.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListAvailableModelsResponseDataItemModelType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ListAvailableModelsResponseDataItemModelType.Builtin,
                "custom" => ListAvailableModelsResponseDataItemModelType.Custom,
                _ => null,
            };
        }
    }
}