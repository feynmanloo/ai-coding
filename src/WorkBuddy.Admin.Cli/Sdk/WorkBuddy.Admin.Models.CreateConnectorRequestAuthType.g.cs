
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateConnectorRequestAuthType
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        BearerToken,
        /// <summary>
        ///
        /// </summary>
        McpOauth,
        /// <summary>
        ///
        /// </summary>
        Oauth2Code,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateConnectorRequestAuthTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateConnectorRequestAuthType value)
        {
            return value switch
            {
                CreateConnectorRequestAuthType.ApiKey => "api_key",
                CreateConnectorRequestAuthType.BearerToken => "bearer_token",
                CreateConnectorRequestAuthType.McpOauth => "mcp_oauth",
                CreateConnectorRequestAuthType.Oauth2Code => "oauth2_code",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateConnectorRequestAuthType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => CreateConnectorRequestAuthType.ApiKey,
                "bearer_token" => CreateConnectorRequestAuthType.BearerToken,
                "mcp_oauth" => CreateConnectorRequestAuthType.McpOauth,
                "oauth2_code" => CreateConnectorRequestAuthType.Oauth2Code,
                _ => null,
            };
        }
    }
}