
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 产生用量的场景：<br/>
    /// - `Chat`：AI 问答<br/>
    /// - `CUE`：代码补全
    /// </summary>
    public enum UsageDetailItemScene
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
    public static class UsageDetailItemSceneExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageDetailItemScene value)
        {
            return value switch
            {
                UsageDetailItemScene.Cue => "CUE",
                UsageDetailItemScene.Chat => "Chat",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageDetailItemScene? ToEnum(string value)
        {
            return value switch
            {
                "CUE" => UsageDetailItemScene.Cue,
                "Chat" => UsageDetailItemScene.Chat,
                _ => null,
            };
        }
    }
}