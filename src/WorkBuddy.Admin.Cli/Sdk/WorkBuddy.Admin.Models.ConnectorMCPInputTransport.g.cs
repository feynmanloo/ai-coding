
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum ConnectorMCPInputTransport
    {
        /// <summary>
        ///
        /// </summary>
        Http,
        /// <summary>
        ///
        /// </summary>
        Sse,
        /// <summary>
        ///
        /// </summary>
        StreamableHttp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConnectorMCPInputTransportExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConnectorMCPInputTransport value)
        {
            return value switch
            {
                ConnectorMCPInputTransport.Http => "http",
                ConnectorMCPInputTransport.Sse => "sse",
                ConnectorMCPInputTransport.StreamableHttp => "streamable_http",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConnectorMCPInputTransport? ToEnum(string value)
        {
            return value switch
            {
                "http" => ConnectorMCPInputTransport.Http,
                "sse" => ConnectorMCPInputTransport.Sse,
                "streamable_http" => ConnectorMCPInputTransport.StreamableHttp,
                _ => null,
            };
        }
    }
}