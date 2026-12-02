
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetConnectorOauthRedirectUrlResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectorRef")]
        public string? ConnectorRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirectUrl")]
        public string? RedirectUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetConnectorOauthRedirectUrlResponseDataSourceJsonConverter))]
        public global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource? Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetConnectorOauthRedirectUrlResponseData" /> class.
        /// </summary>
        /// <param name="connectorRef"></param>
        /// <param name="redirectUrl"></param>
        /// <param name="source"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetConnectorOauthRedirectUrlResponseData(
            string? connectorRef,
            string? redirectUrl,
            global::WorkBuddy.Admin.GetConnectorOauthRedirectUrlResponseDataSource? source)
        {
            this.ConnectorRef = connectorRef;
            this.RedirectUrl = redirectUrl;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetConnectorOauthRedirectUrlResponseData" /> class.
        /// </summary>
        public GetConnectorOauthRedirectUrlResponseData()
        {
        }

    }
}