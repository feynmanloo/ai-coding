
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 产生用量的模型功能类型：<br/>
    /// - `Chat`：AI 问答<br/>
    /// - `CUE`：代码补全
    /// </summary>
    public enum UsageModelType
    {
        /// <summary>
        ///
        /// </summary>
        Cue,
        /// <summary>
        ///
        /// </summary>
        Chat,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageModelTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageModelType value)
        {
            return value switch
            {
                UsageModelType.Cue => "CUE",
                UsageModelType.Chat => "Chat",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageModelType? ToEnum(string value)
        {
            return value switch
            {
                "CUE" => UsageModelType.Cue,
                "Chat" => UsageModelType.Chat,
                _ => null,
            };
        }
    }
}