
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
    /// </summary>
    public sealed partial class MarketConnectorConfig
    {
        /// <summary>
        /// 必须且只能包含一个 server。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("servers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qoder.Admin.MarketConnectorServer> Servers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketConnectorConfig" /> class.
        /// </summary>
        /// <param name="servers">
        /// 必须且只能包含一个 server。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketConnectorConfig(
            global::System.Collections.Generic.IList<global::Qoder.Admin.MarketConnectorServer> servers)
        {
            this.Servers = servers ?? throw new global::System.ArgumentNullException(nameof(servers));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketConnectorConfig" /> class.
        /// </summary>
        public MarketConnectorConfig()
        {
        }

    }
}