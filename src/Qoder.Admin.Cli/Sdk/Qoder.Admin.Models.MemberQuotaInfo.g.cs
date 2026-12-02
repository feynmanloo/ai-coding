
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 配额信息。
    /// </summary>
    public sealed partial class MemberQuotaInfo
    {
        /// <summary>
        /// 配额汇总。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quotaSummary")]
        public global::Qoder.Admin.MemberQuotaSummary? QuotaSummary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberQuotaInfo" /> class.
        /// </summary>
        /// <param name="quotaSummary">
        /// 配额汇总。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberQuotaInfo(
            global::Qoder.Admin.MemberQuotaSummary? quotaSummary)
        {
            this.QuotaSummary = quotaSummary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberQuotaInfo" /> class.
        /// </summary>
        public MemberQuotaInfo()
        {
        }

    }
}