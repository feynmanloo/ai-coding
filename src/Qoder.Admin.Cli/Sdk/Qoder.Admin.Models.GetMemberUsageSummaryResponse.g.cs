
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员用量汇总结果。
    /// </summary>
    public sealed partial class GetMemberUsageSummaryResponse
    {
        /// <summary>
        /// 汇总结果，key 为分组名称（来源或操作），value 为该分组的总 Credits 消耗（保留两位小数）；无用量数据时为空对象。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::System.Collections.Generic.Dictionary<string, double>? Summary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMemberUsageSummaryResponse" /> class.
        /// </summary>
        /// <param name="summary">
        /// 汇总结果，key 为分组名称（来源或操作），value 为该分组的总 Credits 消耗（保留两位小数）；无用量数据时为空对象。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMemberUsageSummaryResponse(
            global::System.Collections.Generic.Dictionary<string, double>? summary)
        {
            this.Summary = summary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMemberUsageSummaryResponse" /> class.
        /// </summary>
        public GetMemberUsageSummaryResponse()
        {
        }

    }
}