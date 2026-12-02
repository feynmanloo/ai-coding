
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUsageQuotaCycleResponse2
    {
        /// <summary>
        /// 企业额度控制周期信息
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.GetUsageQuotaCycleResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageQuotaCycleResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 企业额度控制周期信息
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUsageQuotaCycleResponse2(
            global::WorkBuddy.Admin.GetUsageQuotaCycleResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageQuotaCycleResponse2" /> class.
        /// </summary>
        public GetUsageQuotaCycleResponse2()
        {
        }

    }
}