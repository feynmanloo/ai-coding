
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// AI 使用场景（大写）。
    /// </summary>
    public enum AiCodeSource
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Inlinechat,
        /// <summary>
        ///
        /// </summary>
        Next,
        /// <summary>
        ///
        /// </summary>
        Quest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AiCodeSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AiCodeSource value)
        {
            return value switch
            {
                AiCodeSource.Agent => "AGENT",
                AiCodeSource.Inlinechat => "INLINECHAT",
                AiCodeSource.Next => "NEXT",
                AiCodeSource.Quest => "QUEST",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AiCodeSource? ToEnum(string value)
        {
            return value switch
            {
                "AGENT" => AiCodeSource.Agent,
                "INLINECHAT" => AiCodeSource.Inlinechat,
                "NEXT" => AiCodeSource.Next,
                "QUEST" => AiCodeSource.Quest,
                _ => null,
            };
        }
    }
}