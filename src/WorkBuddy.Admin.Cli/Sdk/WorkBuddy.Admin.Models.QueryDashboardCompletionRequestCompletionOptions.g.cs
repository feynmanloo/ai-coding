
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 补全分析特有选项
    /// </summary>
    public sealed partial class QueryDashboardCompletionRequestCompletionOptions
    {
        /// <summary>
        /// 语言筛选（多选）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languageFilter")]
        public global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilter? LanguageFilter { get; set; }

        /// <summary>
        /// 模型筛选（多选）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModels? Models { get; set; }

        /// <summary>
        /// 分布维度<br/>
        /// Example: clientName
        /// </summary>
        /// <example>clientName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("distributionDimension")]
        public string? DistributionDimension { get; set; }

        /// <summary>
        /// 统计类型（如count、line、character）<br/>
        /// Example: count
        /// </summary>
        /// <example>count</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statisticsType")]
        public string? StatisticsType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardCompletionRequestCompletionOptions" /> class.
        /// </summary>
        /// <param name="languageFilter">
        /// 语言筛选（多选）
        /// </param>
        /// <param name="models">
        /// 模型筛选（多选）
        /// </param>
        /// <param name="distributionDimension">
        /// 分布维度<br/>
        /// Example: clientName
        /// </param>
        /// <param name="statisticsType">
        /// 统计类型（如count、line、character）<br/>
        /// Example: count
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardCompletionRequestCompletionOptions(
            global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsLanguageFilter? languageFilter,
            global::WorkBuddy.Admin.QueryDashboardCompletionRequestCompletionOptionsModels? models,
            string? distributionDimension,
            string? statisticsType)
        {
            this.LanguageFilter = languageFilter;
            this.Models = models;
            this.DistributionDimension = distributionDimension;
            this.StatisticsType = statisticsType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardCompletionRequestCompletionOptions" /> class.
        /// </summary>
        public QueryDashboardCompletionRequestCompletionOptions()
        {
        }

    }
}