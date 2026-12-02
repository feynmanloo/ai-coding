
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicMetaDomain
    {
        /// <summary>
        /// 建议放行的精确域名或 `*.` 通配域名（已去除首尾空白并转小写）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        /// `pattern` 下的细粒度域名说明；未配置或为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomainDetail>? Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaDomain" /> class.
        /// </summary>
        /// <param name="pattern">
        /// 建议放行的精确域名或 `*.` 通配域名（已去除首尾空白并转小写）。
        /// </param>
        /// <param name="details">
        /// `pattern` 下的细粒度域名说明；未配置或为空时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicMetaDomain(
            string pattern,
            global::System.Collections.Generic.IList<global::Qoder.Admin.PublicMetaDomainDetail>? details)
        {
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.Details = details;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicMetaDomain" /> class.
        /// </summary>
        public PublicMetaDomain()
        {
        }

    }
}