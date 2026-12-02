
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSessionUsageDetailsData
    {
        /// <summary>
        /// 会话维度的用量明细列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSessionUsageDetailsData" /> class.
        /// </summary>
        /// <param name="items">
        /// 会话维度的用量明细列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSessionUsageDetailsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSessionUsageDetailsData" /> class.
        /// </summary>
        public ListSessionUsageDetailsData()
        {
        }

    }
}