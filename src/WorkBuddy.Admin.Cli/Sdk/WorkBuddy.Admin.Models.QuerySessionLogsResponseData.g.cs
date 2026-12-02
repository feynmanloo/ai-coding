
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QuerySessionLogsResponseData
    {
        /// <summary>
        /// 符合筛选条件的总记录数<br/>
        /// Example: 128
        /// </summary>
        /// <example>128</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 当前页码<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 对话日志列表，默认按请求时间倒序
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("records")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QuerySessionLogsResponseDataRecord>? Records { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsResponseData" /> class.
        /// </summary>
        /// <param name="total">
        /// 符合筛选条件的总记录数<br/>
        /// Example: 128
        /// </param>
        /// <param name="pageNum">
        /// 当前页码<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小<br/>
        /// Example: 20
        /// </param>
        /// <param name="records">
        /// 对话日志列表，默认按请求时间倒序
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuerySessionLogsResponseData(
            long? total,
            int? pageNum,
            int? pageSize,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QuerySessionLogsResponseDataRecord>? records)
        {
            this.Total = total;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.Records = records;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsResponseData" /> class.
        /// </summary>
        public QuerySessionLogsResponseData()
        {
        }

    }
}