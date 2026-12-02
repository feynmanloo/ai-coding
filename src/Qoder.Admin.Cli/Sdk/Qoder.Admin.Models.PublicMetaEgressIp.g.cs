
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicMetaEgressIp
    {
        /// <summary>
        /// 规范化后的 IP 地址。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ip { get; set; }

        /// <summary>
        /// 地址版本，由地址本身推导。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ipVersion")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.PublicMetaEgressIpIpVersionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.PublicMetaEgressIpIpVersion IpVersion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaEgressIp" /> class.
        /// </summary>
        /// <param name="ip">
        /// 规范化后的 IP 地址。
        /// </param>
        /// <param name="ipVersion">
        /// 地址版本，由地址本身推导。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicMetaEgressIp(
            string ip,
            global::Qoder.Admin.PublicMetaEgressIpIpVersion ipVersion)
        {
            this.Ip = ip ?? throw new global::System.ArgumentNullException(nameof(ip));
            this.IpVersion = ipVersion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaEgressIp" /> class.
        /// </summary>
        public PublicMetaEgressIp()
        {
        }

    }
}