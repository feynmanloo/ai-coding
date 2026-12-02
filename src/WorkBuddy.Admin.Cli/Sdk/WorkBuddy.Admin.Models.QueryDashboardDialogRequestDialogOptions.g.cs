
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 对话分析特有选项
    /// </summary>
    public sealed partial class QueryDashboardDialogRequestDialogOptions
    {
        /// <summary>
        /// 分布维度<br/>
        /// Example: clientName
        /// </summary>
        /// <example>clientName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("distributionDimension")]
        public string? DistributionDimension { get; set; }

        /// <summary>
        /// 能力筛选（多选）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("abilities")]
        public global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilities? Abilities { get; set; }

        /// <summary>
        /// 模型筛选（多选）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModels? Models { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardDialogRequestDialogOptions" /> class.
        /// </summary>
        /// <param name="distributionDimension">
        /// 分布维度<br/>
        /// Example: clientName
        /// </param>
        /// <param name="abilities">
        /// 能力筛选（多选）
        /// </param>
        /// <param name="models">
        /// 模型筛选（多选）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardDialogRequestDialogOptions(
            string? distributionDimension,
            global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsAbilities? abilities,
            global::WorkBuddy.Admin.QueryDashboardDialogRequestDialogOptionsModels? models)
        {
            this.DistributionDimension = distributionDimension;
            this.Abilities = abilities;
            this.Models = models;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardDialogRequestDialogOptions" /> class.
        /// </summary>
        public QueryDashboardDialogRequestDialogOptions()
        {
        }

    }
}