
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilityMetricSummaryResponseData
    {
        /// <summary>
        /// 按入参 metrics 顺序回填
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseDataField>? Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryResponseData" /> class.
        /// </summary>
        /// <param name="fields">
        /// 按入参 metrics 顺序回填
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilityMetricSummaryResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponseDataField>? fields)
        {
            this.Fields = fields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilityMetricSummaryResponseData" /> class.
        /// </summary>
        public QueryObservabilityMetricSummaryResponseData()
        {
        }

    }
}