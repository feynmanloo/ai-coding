
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务网络元信息（访问域名与出口 IP）。
    /// </summary>
    public sealed partial class PublicMeta
    {
        /// <summary>
        /// 当前生效的全部服务出口 IP，按地址排序并去重。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("egressIps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaEgressIp> EgressIps { get; set; }

        /// <summary>
        /// 当前生效的粗粒度域名列表；没有域名时返回空数组 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomain> Domains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMeta" /> class.
        /// </summary>
        /// <param name="egressIps">
        /// 当前生效的全部服务出口 IP，按地址排序并去重。
        /// </param>
        /// <param name="domains">
        /// 当前生效的粗粒度域名列表；没有域名时返回空数组 `[]`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicMeta(
            global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaEgressIp> egressIps,
            global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomain> domains)
        {
            this.EgressIps = egressIps ?? throw new global::System.ArgumentNullException(nameof(egressIps));
            this.Domains = domains ?? throw new global::System.ArgumentNullException(nameof(domains));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMeta" /> class.
        /// </summary>
        public PublicMeta()
        {
        }

    }
}