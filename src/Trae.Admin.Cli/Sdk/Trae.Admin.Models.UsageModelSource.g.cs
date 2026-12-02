
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 模型来源：<br/>
    /// - `Trae`：TRAE 内置模型<br/>
    /// - `Custom`：企业自定义模型
    /// </summary>
    public enum UsageModelSource
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Trae,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageModelSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageModelSource value)
        {
            return value switch
            {
                UsageModelSource.Custom => "Custom",
                UsageModelSource.Trae => "Trae",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageModelSource? ToEnum(string value)
        {
            return value switch
            {
                "Custom" => UsageModelSource.Custom,
                "Trae" => UsageModelSource.Trae,
                _ => null,
            };
        }
    }
}