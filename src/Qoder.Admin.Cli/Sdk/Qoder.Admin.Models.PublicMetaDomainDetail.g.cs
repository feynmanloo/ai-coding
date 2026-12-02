
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicMetaDomainDetail
    {
        /// <summary>
        /// 细粒度精确域名或 `*.` 通配域名。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

        /// <summary>
        /// 该细粒度域名的用途；未配置或为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("purpose")]
        public string? Purpose { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaDomainDetail" /> class.
        /// </summary>
        /// <param name="domain">
        /// 细粒度精确域名或 `*.` 通配域名。
        /// </param>
        /// <param name="purpose">
        /// 该细粒度域名的用途；未配置或为空时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicMetaDomainDetail(
            string domain,
            string? purpose)
        {
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.Purpose = purpose;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaDomainDetail" /> class.
        /// </summary>
        public PublicMetaDomainDetail()
        {
        }

    }
}