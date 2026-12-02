
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 可选，仅支持 client_direct，默认 client_direct。<br/>
    /// Default Value: client_direct
    /// </summary>
    public enum MarketConnectorServerRuntimeKind
    {
        /// <summary>
        ///
        /// </summary>
        ClientDirect,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarketConnectorServerRuntimeKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarketConnectorServerRuntimeKind value)
        {
            return value switch
            {
                MarketConnectorServerRuntimeKind.ClientDirect => "client_direct",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarketConnectorServerRuntimeKind? ToEnum(string value)
        {
            return value switch
            {
                "client_direct" => MarketConnectorServerRuntimeKind.ClientDirect,
                _ => null,
            };
        }
    }
}