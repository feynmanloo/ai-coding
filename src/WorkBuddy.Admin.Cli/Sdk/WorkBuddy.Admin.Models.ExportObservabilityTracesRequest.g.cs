
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// traceIds 与 traces 二选一
    /// </summary>
    public sealed partial class ExportObservabilityTracesRequest
    {
        /// <summary>
        /// 待导出的 Trace ID 列表（自动去重；详情默认按近 7 天查询）<br/>
        /// Example: [7d4bd495c4c1406296a2, b385d129de39466ac315]
        /// </summary>
        /// <example>[7d4bd495c4c1406296a2, b385d129de39466ac315]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceIds")]
        public global::System.Collections.Generic.IList<string>? TraceIds { get; set; }

        /// <summary>
        /// 待导出的列表行（推荐）：带开始时间与耗时，详情按每条 Trace 自身时间窗查询；同一 traceId 多行合并，去重后不超过 100 条
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("traces")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>? Traces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportObservabilityTracesRequest" /> class.
        /// </summary>
        /// <param name="traceIds">
        /// 待导出的 Trace ID 列表（自动去重；详情默认按近 7 天查询）<br/>
        /// Example: [7d4bd495c4c1406296a2, b385d129de39466ac315]
        /// </param>
        /// <param name="traces">
        /// 待导出的列表行（推荐）：带开始时间与耗时，详情按每条 Trace 自身时间窗查询；同一 traceId 多行合并，去重后不超过 100 条
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExportObservabilityTracesRequest(
            global::System.Collections.Generic.IList<string>? traceIds,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>? traces)
        {
            this.TraceIds = traceIds;
            this.Traces = traces;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportObservabilityTracesRequest" /> class.
        /// </summary>
        public ExportObservabilityTracesRequest()
        {
        }

    }
}