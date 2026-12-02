
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardGenerationRequest
    {
        /// <summary>
        /// 时间范围筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.TimeRange TimeRange { get; set; }

        /// <summary>
        /// 成员筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.MemberFilter MemberFilter { get; set; }

        /// <summary>
        /// 客户端筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ClientFilter ClientFilter { get; set; }

        /// <summary>
        /// 插件版本筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.PluginFilter PluginFilter { get; set; }

        /// <summary>
        /// 视图类型<br/>
        /// Example: metrics
        /// </summary>
        /// <example>metrics</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("viewType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryDashboardGenerationRequestViewTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType ViewType { get; set; }

        /// <summary>
        /// 代码生成分析特有选项
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generationOptions")]
        public global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptions? GenerationOptions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardGenerationRequest" /> class.
        /// </summary>
        /// <param name="timeRange">
        /// 时间范围筛选
        /// </param>
        /// <param name="memberFilter">
        /// 成员筛选
        /// </param>
        /// <param name="clientFilter">
        /// 客户端筛选
        /// </param>
        /// <param name="pluginFilter">
        /// 插件版本筛选
        /// </param>
        /// <param name="viewType">
        /// 视图类型<br/>
        /// Example: metrics
        /// </param>
        /// <param name="generationOptions">
        /// 代码生成分析特有选项
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardGenerationRequest(
            global::WorkBuddy.Admin.TimeRange timeRange,
            global::WorkBuddy.Admin.MemberFilter memberFilter,
            global::WorkBuddy.Admin.ClientFilter clientFilter,
            global::WorkBuddy.Admin.PluginFilter pluginFilter,
            global::WorkBuddy.Admin.QueryDashboardGenerationRequestViewType viewType,
            global::WorkBuddy.Admin.QueryDashboardGenerationRequestGenerationOptions? generationOptions)
        {
            this.TimeRange = timeRange ?? throw new global::System.ArgumentNullException(nameof(timeRange));
            this.MemberFilter = memberFilter ?? throw new global::System.ArgumentNullException(nameof(memberFilter));
            this.ClientFilter = clientFilter ?? throw new global::System.ArgumentNullException(nameof(clientFilter));
            this.PluginFilter = pluginFilter ?? throw new global::System.ArgumentNullException(nameof(pluginFilter));
            this.ViewType = viewType;
            this.GenerationOptions = generationOptions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardGenerationRequest" /> class.
        /// </summary>
        public QueryDashboardGenerationRequest()
        {
        }

    }
}