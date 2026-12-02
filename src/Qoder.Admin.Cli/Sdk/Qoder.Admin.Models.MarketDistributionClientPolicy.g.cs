
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// configurable：允许用户配置启停；force_enabled：可见且强制启用；silent_enabled：静默启用。scope 非 none 时请求必填。历史内容无法映射到上述策略时，响应可为 null。
    /// </summary>
    public enum MarketDistributionClientPolicy
    {
        /// <summary>
        ///
        /// </summary>
        Configurable,
        /// <summary>
        ///
        /// </summary>
        ForceEnabled,
        /// <summary>
        ///
        /// </summary>
        SilentEnabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketDistributionClientPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketDistributionClientPolicy value)
        {
            return value switch
            {
                MarketDistributionClientPolicy.Configurable => "configurable",
                MarketDistributionClientPolicy.ForceEnabled => "force_enabled",
                MarketDistributionClientPolicy.SilentEnabled => "silent_enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketDistributionClientPolicy? ToEnum(string value)
        {
            return value switch
            {
                "configurable" => MarketDistributionClientPolicy.Configurable,
                "force_enabled" => MarketDistributionClientPolicy.ForceEnabled,
                "silent_enabled" => MarketDistributionClientPolicy.SilentEnabled,
                _ => null,
            };
        }
    }
}