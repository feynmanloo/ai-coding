
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateConnectorCredentialResponse2
    {
        /// <summary>
        /// 认证配置只读视图，敏感值固定脱敏为 `********`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.ConnectorCredential? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorCredentialResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 认证配置只读视图，敏感值固定脱敏为 `********`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateConnectorCredentialResponse2(
            global::WorkBuddy.Admin.ConnectorCredential? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConnectorCredentialResponse2" /> class.
        /// </summary>
        public UpdateConnectorCredentialResponse2()
        {
        }

    }
}