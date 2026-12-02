
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMemberLimitsResponse2
    {
        /// <summary>
        /// 批量限量配置查询结果
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 批量限量配置查询结果
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberLimitsResponse2(
            global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponse2" /> class.
        /// </summary>
        public QueryUsageMemberLimitsResponse2()
        {
        }

    }
}