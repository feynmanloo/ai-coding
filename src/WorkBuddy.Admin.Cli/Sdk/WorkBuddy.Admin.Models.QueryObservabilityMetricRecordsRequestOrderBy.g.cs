
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// TopN 排序
    /// </summary>
    public sealed partial class QueryObservabilityMetricRecordsRequestOrderBy
    {
        /// <summary>
        /// 排序指标名（白名单）<br/>
        /// Example: model_request_count
        /// </summary>
        /// <example>model_request_count</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// 排序方向<br/>
        /// Default Value: desc<br/>
        /// Example: desc
        /// </summary>
        /// <example>desc</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryObservabilityMetricRecordsRequestOrderByOrderJsonConverter))]
        public global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder? Order { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequestOrderBy" /> class.
        /// </summary>
        /// <param name="key">
        /// 排序指标名（白名单）<br/>
        /// Example: model_request_count
        /// </param>
        /// <param name="order">
        /// 排序方向<br/>
        /// Default Value: desc<br/>
        /// Example: desc
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricRecordsRequestOrderBy(
            string? key,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderByOrder? order)
        {
            this.Key = key;
            this.Order = order;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricRecordsRequestOrderBy" /> class.
        /// </summary>
        public QueryObservabilityMetricRecordsRequestOrderBy()
        {
        }

    }
}