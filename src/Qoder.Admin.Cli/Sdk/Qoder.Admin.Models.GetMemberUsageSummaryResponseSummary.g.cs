
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 汇总结果，key 为分组名称（来源或操作），value 为该分组的总 Credits 消耗（保留两位小数）；无用量数据时为空对象。
    /// </summary>
    public sealed partial class GetMemberUsageSummaryResponseSummary
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}