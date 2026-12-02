
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 代码生成分析特有选项
    /// </summary>
    public sealed partial class QueryDashboardGenerationRequestGenerationOptions
    {
        /// <summary>
        /// 分布维度<br/>
        /// Example: clientName
        /// </summary>
        /// <example>clientName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("distributionDimension")]
        public string? DistributionDimension { get; set; }

        /// <summary>
        /// 统计类型（如line、character）<br/>
        /// Example: line
        /// </summary>
        /// <example>line</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statisticsType")]
        public string? StatisticsType { get; set; }

        /// <summary>
        /// 语言筛选（多选）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languageFilter")]
        public global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilter? LanguageFilter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardGenerationRequestGenerationOptions" /> class.
        /// </summary>
        /// <param name="distributionDimension">
        /// 分布维度<br/>
        /// Example: clientName
        /// </param>
        /// <param name="statisticsType">
        /// 统计类型（如line、character）<br/>
        /// Example: line
        /// </param>
        /// <param name="languageFilter">
        /// 语言筛选（多选）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardGenerationRequestGenerationOptions(
            string? distributionDimension,
            string? statisticsType,
            global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptionsLanguageFilter? languageFilter)
        {
            this.DistributionDimension = distributionDimension;
            this.StatisticsType = statisticsType;
            this.LanguageFilter = languageFilter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardGenerationRequestGenerationOptions" /> class.
        /// </summary>
        public QueryDashboardGenerationRequestGenerationOptions()
        {
        }

    }
}