
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 连接协议。
    /// </summary>
    public enum MarketConnectorServerProtocol
    {
        /// <summary>
        ///
        /// </summary>
        Sse,
        /// <summary>
        ///
        /// </summary>
        Stdio,
        /// <summary>
        ///
        /// </summary>
        StreamableHttp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketConnectorServerProtocolExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketConnectorServerProtocol value)
        {
            return value switch
            {
                MarketConnectorServerProtocol.Sse => "sse",
                MarketConnectorServerProtocol.Stdio => "stdio",
                MarketConnectorServerProtocol.StreamableHttp => "streamable_http",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketConnectorServerProtocol? ToEnum(string value)
        {
            return value switch
            {
                "sse" => MarketConnectorServerProtocol.Sse,
                "stdio" => MarketConnectorServerProtocol.Stdio,
                "streamable_http" => MarketConnectorServerProtocol.StreamableHttp,
                _ => null,
            };
        }
    }
}