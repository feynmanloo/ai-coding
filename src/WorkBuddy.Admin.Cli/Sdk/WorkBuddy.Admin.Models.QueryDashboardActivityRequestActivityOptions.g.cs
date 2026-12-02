
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 活跃状态分析特有选项
    /// </summary>
    public sealed partial class QueryDashboardActivityRequestActivityOptions
    {
        /// <summary>
        /// 活跃用户分布维度（如clientName、clientVersion、pluginVersion、none）<br/>
        /// Example: clientName
        /// </summary>
        /// <example>clientName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("distributionDimension")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DistributionDimension { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityRequestActivityOptions" /> class.
        /// </summary>
        /// <param name="distributionDimension">
        /// 活跃用户分布维度（如clientName、clientVersion、pluginVersion、none）<br/>
        /// Example: clientName
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardActivityRequestActivityOptions(
            string distributionDimension)
        {
            this.DistributionDimension = distributionDimension ?? throw new global::System.ArgumentNullException(nameof(distributionDimension));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardActivityRequestActivityOptions" /> class.
        /// </summary>
        public QueryDashboardActivityRequestActivityOptions()
        {
        }

    }
}