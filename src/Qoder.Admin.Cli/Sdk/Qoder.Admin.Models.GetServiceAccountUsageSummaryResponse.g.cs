
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号净用量汇总。
    /// </summary>
    public sealed partial class GetServiceAccountUsageSummaryResponse
    {
        /// <summary>
        /// Credits 净用量，包含负向冲正；没有用量时为 `0`，合计可能为负数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetServiceAccountUsageSummaryResponse" /> class.
        /// </summary>
        /// <param name="credits">
        /// Credits 净用量，包含负向冲正；没有用量时为 `0`，合计可能为负数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetServiceAccountUsageSummaryResponse(
            double? credits)
        {
            this.Credits = credits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetServiceAccountUsageSummaryResponse" /> class.
        /// </summary>
        public GetServiceAccountUsageSummaryResponse()
        {
        }

    }
}