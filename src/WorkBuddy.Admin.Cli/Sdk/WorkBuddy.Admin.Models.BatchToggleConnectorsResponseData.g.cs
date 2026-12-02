
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchToggleConnectorsResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public int? Total { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("succeeded")]
        public int? Succeeded { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed")]
        public int? Failed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failures")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.BatchToggleConnectorsResponseDataFailure>? Failures { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchToggleConnectorsResponseData" /> class.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="succeeded"></param>
        /// <param name="failed"></param>
        /// <param name="failures"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchToggleConnectorsResponseData(
            int? total,
            int? succeeded,
            int? failed,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.BatchToggleConnectorsResponseDataFailure>? failures)
        {
            this.Total = total;
            this.Succeeded = succeeded;
            this.Failed = failed;
            this.Failures = failures;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchToggleConnectorsResponseData" /> class.
        /// </summary>
        public BatchToggleConnectorsResponseData()
        {
        }

    }
}