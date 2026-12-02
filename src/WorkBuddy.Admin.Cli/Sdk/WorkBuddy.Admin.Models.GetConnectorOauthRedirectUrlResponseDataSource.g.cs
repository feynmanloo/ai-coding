
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum GetConnectorOauthRedirectUrlResponseDataSource
    {
        /// <summary>
        ///
        /// </summary>
        Configured,
        /// <summary>
        ///
        /// </summary>
        Derived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetConnectorOauthRedirectUrlResponseDataSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetConnectorOauthRedirectUrlResponseDataSource value)
        {
            return value switch
            {
                GetConnectorOauthRedirectUrlResponseDataSource.Configured => "configured",
                GetConnectorOauthRedirectUrlResponseDataSource.Derived => "derived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetConnectorOauthRedirectUrlResponseDataSource? ToEnum(string value)
        {
            return value switch
            {
                "configured" => GetConnectorOauthRedirectUrlResponseDataSource.Configured,
                "derived" => GetConnectorOauthRedirectUrlResponseDataSource.Derived,
                _ => null,
            };
        }
    }
}