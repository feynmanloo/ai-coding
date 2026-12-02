
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetRepositoryAiContributionData
    {
        /// <summary>
        /// 按仓库维度返回的查询结果。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsRepositoryAiContribution>? Items { get; set; }

        /// <summary>
        /// 分页信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public global::Trae.Admin.TraePagination? Pagination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRepositoryAiContributionData" /> class.
        /// </summary>
        /// <param name="items">
        /// 按仓库维度返回的查询结果。
        /// </param>
        /// <param name="pagination">
        /// 分页信息。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRepositoryAiContributionData(
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsRepositoryAiContribution>? items,
            global::Trae.Admin.TraePagination? pagination)
        {
            this.Items = items;
            this.Pagination = pagination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRepositoryAiContributionData" /> class.
        /// </summary>
        public GetRepositoryAiContributionData()
        {
        }

    }
}