
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 企业当前的额度配置粒度：<br/>
    /// - `all`：为全部模型设置一个总额度。<br/>
    /// - `per_model`：为每个模型单独设置额度。
    /// </summary>
    public enum QuotaGranularity
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        PerModel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuotaGranularityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuotaGranularity value)
        {
            return value switch
            {
                QuotaGranularity.All => "all",
                QuotaGranularity.PerModel => "per_model",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuotaGranularity? ToEnum(string value)
        {
            return value switch
            {
                "all" => QuotaGranularity.All,
                "per_model" => QuotaGranularity.PerModel,
                _ => null,
            };
        }
    }
}