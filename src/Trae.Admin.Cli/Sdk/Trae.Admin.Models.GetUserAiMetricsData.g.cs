
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUserAiMetricsData
    {
        /// <summary>
        /// 成员维度的结果列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserAiMetrics>? Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserAiMetricsData" /> class.
        /// </summary>
        /// <param name="users">
        /// 成员维度的结果列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUserAiMetricsData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsUserAiMetrics>? users)
        {
            this.Users = users;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserAiMetricsData" /> class.
        /// </summary>
        public GetUserAiMetricsData()
        {
        }

    }
}